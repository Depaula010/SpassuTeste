using BibliotecaPessoal.Core.Entities;

namespace BibliotecaPessoal.Core.DTOs;

public class BookRequest
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int PublicationYear { get; set; }
    public ReadingStatus ReadingStatus { get; set; } = ReadingStatus.NotStarted;
}
