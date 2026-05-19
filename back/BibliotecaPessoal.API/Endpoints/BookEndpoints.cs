using BibliotecaPessoal.Core.DTOs;
using BibliotecaPessoal.Core.Entities;
using BibliotecaPessoal.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaPessoal.API.Endpoints;

public static class BookEndpoints
{
    public static WebApplication MapBookEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/books")
            .WithTags("Books");

        group.MapGet("/", GetAll)
            .WithName("GetAllBooks")
            .Produces<PagedResult<BookResponse>>();

        group.MapGet("/{id:guid}", GetById)
            .WithName("GetBookById")
            .Produces<BookResponse>()
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/", Create)
            .WithName("CreateBook")
            .Produces<BookResponse>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status422UnprocessableEntity);

        group.MapPut("/{id:guid}", Update)
            .WithName("UpdateBook")
            .Produces<BookResponse>()
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status422UnprocessableEntity);

        group.MapPatch("/{id:guid}/status", UpdateStatus)
            .WithName("UpdateBookStatus")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:guid}", Delete)
            .WithName("DeleteBook")
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound);

        return app;
    }

    private static async Task<IResult> GetAll(
        IBookService service,
        [FromQuery] int pageNumber        = 1,
        [FromQuery] int pageSize          = 10,
        [FromQuery] string? genre         = null,
        [FromQuery] ReadingStatus? status = null,
        CancellationToken ct              = default)
    {
        var result = await service.GetAllAsync(pageNumber, pageSize, genre, status, ct);
        return Results.Ok(result);
    }

    private static async Task<IResult> GetById(
        Guid id,
        IBookService service,
        CancellationToken ct)
    {
        var book = await service.GetByIdAsync(id, ct);
        return Results.Ok(book);
    }

    private static async Task<IResult> Create(
        BookRequest request,
        IBookService service,
        CancellationToken ct)
    {
        var book = await service.CreateAsync(request, ct);
        return Results.CreatedAtRoute("GetBookById", new { id = book.Id }, book);
    }

    private static async Task<IResult> Update(
        Guid id,
        BookRequest request,
        IBookService service,
        CancellationToken ct)
    {
        var book = await service.UpdateAsync(id, request, ct);
        return Results.Ok(book);
    }

    private static async Task<IResult> UpdateStatus(
        Guid id,
        [FromBody] ReadingStatus status,
        IBookService service,
        CancellationToken ct)
    {
        await service.UpdateReadingStatusAsync(id, status, ct);
        return Results.NoContent();
    }

    private static async Task<IResult> Delete(
        Guid id,
        IBookService service,
        CancellationToken ct)
    {
        await service.DeleteAsync(id, ct);
        return Results.NoContent();
    }
}
