using BibliotecaPessoal.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaPessoal.Infrastructure.Data;

public static class AppDbContextSeed
{
    public static async Task SeedAsync(AppDbContext context)
    {
        // IgnoreQueryFilters garante que livros soft-deleted também sejam contados
        if (await context.Books.IgnoreQueryFilters().AnyAsync()) return;

        var books = new List<Book>
        {
            new() { Title = "Clean Code", Author = "Robert C. Martin", Genre = "Technology", PublicationYear = 2008, ReadingStatus = ReadingStatus.Completed  },
            new() { Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Genre = "Technology", PublicationYear = 1999, ReadingStatus = ReadingStatus.Completed },
            new() { Title = "Design Patterns", Author = "Gang of Four", Genre = "Technology", PublicationYear = 1994, ReadingStatus = ReadingStatus.Reading },
            new() { Title = "Domain-Driven Design", Author = "Eric Evans", Genre = "Technology", PublicationYear = 2003, ReadingStatus = ReadingStatus.NotStarted },
            new() { Title = "The Hitchhiker's Guide to the Galaxy", Author = "Douglas Adams", Genre = "Fiction", PublicationYear = 1979, ReadingStatus = ReadingStatus.Completed }
        };

        context.Books.AddRange(books);
        await context.SaveChangesAsync();
    }
}
