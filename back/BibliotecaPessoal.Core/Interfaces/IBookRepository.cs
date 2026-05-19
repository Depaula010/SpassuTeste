using BibliotecaPessoal.Core.Entities;

namespace BibliotecaPessoal.Core.Interfaces;

public interface IBookRepository
{
    Task<(IEnumerable<Book> Books, int TotalCount)> GetAllAsync(int pageNumber, int pageSize, string? genre, ReadingStatus? status, CancellationToken ct = default);
    Task<Book?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Book> CreateAsync(Book book, CancellationToken ct = default);
    Task<Book> UpdateAsync(Book book, CancellationToken ct = default);
    Task DeleteAsync(Book book, CancellationToken ct = default);
}
