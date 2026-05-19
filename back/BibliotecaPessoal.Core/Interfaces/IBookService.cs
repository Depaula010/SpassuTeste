using BibliotecaPessoal.Core.DTOs;
using BibliotecaPessoal.Core.Entities;

namespace BibliotecaPessoal.Core.Interfaces;

public interface IBookService
{
    Task<PagedResult<BookResponse>> GetAllAsync(int pageNumber, int pageSize, string? genre, ReadingStatus? status, CancellationToken ct = default);
    Task<BookResponse> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<BookResponse> CreateAsync(BookRequest request, CancellationToken ct = default);
    Task<BookResponse> UpdateAsync(Guid id, BookRequest request, CancellationToken ct = default);
    Task UpdateReadingStatusAsync(Guid id, ReadingStatus status, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
