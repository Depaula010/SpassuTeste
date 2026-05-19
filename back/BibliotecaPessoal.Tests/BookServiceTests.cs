using BibliotecaPessoal.Core.DTOs;
using BibliotecaPessoal.Core.Entities;
using BibliotecaPessoal.Core.Exceptions;
using BibliotecaPessoal.Core.Interfaces;
using BibliotecaPessoal.Core.Services;
using FluentAssertions;
using FluentValidation;
using Moq;

namespace BibliotecaPessoal.Tests;

public class BookServiceTests
{
    private readonly Mock<IBookRepository> _repoMock;
    private readonly BookService _sut;

    public BookServiceTests()
    {
        _repoMock = new Mock<IBookRepository>();
        _sut      = new BookService(_repoMock.Object);
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private static BookRequest ValidRequest() => new()
    {
        Title           = "Clean Architecture",
        Author          = "Robert C. Martin",
        Genre           = "Technology",
        PublicationYear = 2017,
        ReadingStatus   = ReadingStatus.NotStarted
    };

    private static Book BookFromRequest(BookRequest r) => new()
    {
        Id              = Guid.NewGuid(),
        Title           = r.Title,
        Author          = r.Author,
        Genre           = r.Genre,
        PublicationYear = r.PublicationYear,
        ReadingStatus   = r.ReadingStatus
    };

    // ── 1 ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ValidBook_ReturnsBookResponse()
    {
        var request = ValidRequest();
        _repoMock.Setup(r => r.CreateAsync(It.IsAny<Book>(), default))
                 .ReturnsAsync((Book b, CancellationToken _) => b);

        var result = await _sut.CreateAsync(request);

        result.Should().NotBeNull();
        result.Title.Should().Be(request.Title);
        result.Author.Should().Be(request.Author);
        _repoMock.Verify(r => r.CreateAsync(It.IsAny<Book>(), default), Times.Once);
    }

    // ── 2 ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_EmptyTitle_ThrowsValidationException()
    {
        var request = ValidRequest();
        request.Title = string.Empty;

        Func<Task> act = () => _sut.CreateAsync(request);

        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*Title*");
    }

    // ── 3 ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_EmptyAuthor_ThrowsValidationException()
    {
        var request = ValidRequest();
        request.Author = string.Empty;

        Func<Task> act = () => _sut.CreateAsync(request);

        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage("*Author*");
    }

    // ── 4 ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ExistingBook_UpdatesSuccessfully()
    {
        var id      = Guid.NewGuid();
        var request = ValidRequest();
        request.Title = "Updated Title";

        var existing = BookFromRequest(ValidRequest());
        existing.Id  = id;

        _repoMock.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(existing);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Book>(), default))
                 .ReturnsAsync((Book b, CancellationToken _) => b);

        var result = await _sut.UpdateAsync(id, request);

        result.Title.Should().Be("Updated Title");
        _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Book>(), default), Times.Once);
    }

    // ── 5 ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_NonExistentBook_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _repoMock.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync((Book?)null);

        Func<Task> act = () => _sut.UpdateAsync(id, ValidRequest());

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // ── 6 ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateReadingStatus_ValidStatus_UpdatesSuccessfully()
    {
        var id   = Guid.NewGuid();
        var book = BookFromRequest(ValidRequest());
        book.Id  = id;

        _repoMock.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(book);
        _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Book>(), default))
                 .ReturnsAsync((Book b, CancellationToken _) => b);

        await _sut.UpdateReadingStatusAsync(id, ReadingStatus.Completed);

        _repoMock.Verify(r =>
            r.UpdateAsync(It.Is<Book>(b => b.ReadingStatus == ReadingStatus.Completed), default),
            Times.Once);
    }

    // ── 7 ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ExistingBook_SoftDeletesBook()
    {
        var id   = Guid.NewGuid();
        var book = BookFromRequest(ValidRequest());
        book.Id  = id;

        _repoMock.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync(book);
        _repoMock.Setup(r => r.DeleteAsync(It.IsAny<Book>(), default)).Returns(Task.CompletedTask);

        await _sut.DeleteAsync(id);

        _repoMock.Verify(r => r.DeleteAsync(It.Is<Book>(b => b.Id == id), default), Times.Once);
    }

    // ── 8 ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_NonExistentBook_ThrowsNotFoundException()
    {
        var id = Guid.NewGuid();
        _repoMock.Setup(r => r.GetByIdAsync(id, default)).ReturnsAsync((Book?)null);

        Func<Task> act = () => _sut.DeleteAsync(id);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    // ── 9 ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_WithPagination_ReturnsCorrectPage()
    {
        var page2Books = new List<Book>
        {
            BookFromRequest(ValidRequest()),
            BookFromRequest(ValidRequest())
        };

        _repoMock.Setup(r => r.GetAllAsync(2, 5, null, null, default))
                 .ReturnsAsync((page2Books, 12)); // 12 total → 3 páginas de 5

        var result = await _sut.GetAllAsync(2, 5, null, null);

        result.PageNumber.Should().Be(2);
        result.PageSize.Should().Be(5);
        result.TotalCount.Should().Be(12);
        result.TotalPages.Should().Be(3);
        result.Data.Should().HaveCount(2);
    }

    // ── 10 ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_FilterByGenre_ReturnsOnlyMatchingBooks()
    {
        var techBooks = new List<Book>
        {
            BookFromRequest(ValidRequest()),
            BookFromRequest(ValidRequest())
        };

        _repoMock.Setup(r => r.GetAllAsync(1, 10, "Technology", null, default))
                 .ReturnsAsync((techBooks, 2));

        var result = await _sut.GetAllAsync(1, 10, "Technology", null);

        result.Data.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
        _repoMock.Verify(r => r.GetAllAsync(1, 10, "Technology", null, default), Times.Once);
    }
}
