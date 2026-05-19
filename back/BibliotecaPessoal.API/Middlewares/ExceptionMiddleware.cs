using BibliotecaPessoal.Core.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace BibliotecaPessoal.API.Middlewares;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next   = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/problem+json";

        var (statusCode, title, detail, errors) = ex switch
        {
            NotFoundException nfe =>
                (StatusCodes.Status404NotFound, "Not Found", nfe.Message, (IEnumerable<string>?)null),

            ValidationException ve =>
                (StatusCodes.Status422UnprocessableEntity, "Validation Failed",
                 "One or more validation errors occurred.",
                 ve.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")),

            _ =>
                (StatusCodes.Status500InternalServerError, "Internal Server Error",
                 "An unexpected error occurred.", null)
        };

        context.Response.StatusCode = statusCode;

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title  = title,
            Detail = detail
        };

        if (errors != null)
            problem.Extensions["errors"] = errors;

        var json = JsonSerializer.Serialize(problem,
            new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

        await context.Response.WriteAsync(json);
    }
}
