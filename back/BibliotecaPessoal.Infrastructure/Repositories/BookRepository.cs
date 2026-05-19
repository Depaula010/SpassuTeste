using BibliotecaPessoal.Core.Entities;
using BibliotecaPessoal.Core.Interfaces;
using BibliotecaPessoal.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaPessoal.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly AppDbContext _context;

    public BookRepository(AppDbContext context) => _context = context;

    public async Task<(IEnumerable<Book> Books, int TotalCount)> GetAllAsync(
        int pageNumber,
        int pageSize,
        string? genre,
        ReadingStatus? status,
        CancellationToken ct = default)
    {
        var query = _context.Books.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(genre))
            query = query.Where(b => b.Genre.ToLower() == genre.ToLower());

        if (status.HasValue)
            query = query.Where(b => b.ReadingStatus == status.Value);

        var total = await query.CountAsync(ct);

        var books = await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (books, total);
    }

    public async Task<Book?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Books.FirstOrDefaultAsync(b => b.Id == id, ct);

    public async Task<Book> CreateAsync(Book book, CancellationToken ct = default)
    {
        _context.Books.Add(book);
        await _context.SaveChangesAsync(ct);
        return book;
    }

    public async Task<Book> UpdateAsync(Book book, CancellationToken ct = default)
    {
        _context.Books.Update(book);
        await _context.SaveChangesAsync(ct);
        return book;
    }

    public async Task DeleteAsync(Book book, CancellationToken ct = default)
    {
        book.IsDeleted = true;
        book.UpdatedAt = DateTime.UtcNow;
        _context.Books.Update(book);
        await _context.SaveChangesAsync(ct);
    }
}
