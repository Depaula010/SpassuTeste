using BibliotecaPessoal.Core.DTOs;
using BibliotecaPessoal.Core.Entities;
using BibliotecaPessoal.Core.Exceptions;
using BibliotecaPessoal.Core.Interfaces;
using BibliotecaPessoal.Core.Validators;
using FluentValidation;

namespace BibliotecaPessoal.Core.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _repository;
    private readonly BookRequestValidator _validator;

    public BookService(IBookRepository repository)
    {
        _repository = repository;
        _validator  = new BookRequestValidator();
    }

    public async Task<PagedResult<BookResponse>> GetAllAsync(int pageNumber, int pageSize, string? genre, ReadingStatus? status, CancellationToken ct = default)
    {
        var (books, total) = await _repository.GetAllAsync(pageNumber, pageSize, genre, status, ct);
        return new PagedResult<BookResponse>
        {
            Data       = books.Select(MapToResponse),
            TotalCount = total,
            PageNumber = pageNumber,
            PageSize   = pageSize
        };
    }

    public async Task<BookResponse> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var book = await _repository.GetByIdAsync(id, ct) ?? throw new NotFoundException(nameof(Book), id);
        return MapToResponse(book);
    }

    public async Task<BookResponse> CreateAsync(BookRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateAndThrowAsync(request, ct);
        var book = MapToEntity(request);
        var created = await _repository.CreateAsync(book, ct);
        return MapToResponse(created);
    }

    public async Task<BookResponse> UpdateAsync(Guid id, BookRequest request, CancellationToken ct = default)
    {
        await _validator.ValidateAndThrowAsync(request, ct);
        var book = await _repository.GetByIdAsync(id, ct) ?? throw new NotFoundException(nameof(Book), id);

        book.Title = request.Title;
        book.Author = request.Author;
        book.Genre = request.Genre;
        book.PublicationYear = request.PublicationYear;
        book.ReadingStatus = request.ReadingStatus;
        book.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(book, ct);
        return MapToResponse(updated);
    }

    public async Task UpdateReadingStatusAsync(Guid id, ReadingStatus status, CancellationToken ct = default)
    {
        var book = await _repository.GetByIdAsync(id, ct) ?? throw new NotFoundException(nameof(Book), id);
        book.ReadingStatus = status;
        book.UpdatedAt     = DateTime.UtcNow;
        await _repository.UpdateAsync(book, ct);
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var book = await _repository.GetByIdAsync(id, ct) ?? throw new NotFoundException(nameof(Book), id);
        await _repository.DeleteAsync(book, ct);
    }

    private static Book MapToEntity(BookRequest r) => new()
    {
        Title = r.Title,
        Author = r.Author,
        Genre = r.Genre,
        PublicationYear = r.PublicationYear,
        ReadingStatus = r.ReadingStatus
    };

    private static BookResponse MapToResponse(Book b) => new()
    {
        Id = b.Id,
        Title = b.Title,
        Author = b.Author,
        Genre = b.Genre,
        PublicationYear = b.PublicationYear,
        ReadingStatus = b.ReadingStatus,
        CreatedAt = b.CreatedAt,
        UpdatedAt = b.UpdatedAt
    };
}
