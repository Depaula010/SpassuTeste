using BibliotecaPessoal.Core.DTOs;
using FluentValidation;

namespace BibliotecaPessoal.Core.Validators;

public class BookRequestValidator : AbstractValidator<BookRequest>
{
    private static readonly int CurrentYear = DateTime.UtcNow.Year;

    public BookRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Author)
            .NotEmpty().WithMessage("Author is required.")
            .MaximumLength(150).WithMessage("Author must not exceed 150 characters.");

        RuleFor(x => x.Genre)
            .NotEmpty().WithMessage("Genre is required.")
            .MaximumLength(100).WithMessage("Genre must not exceed 100 characters.");

        RuleFor(x => x.PublicationYear)
            .InclusiveBetween(1450, CurrentYear)
            .WithMessage($"PublicationYear must be between 1450 and {CurrentYear}.");

        RuleFor(x => x.ReadingStatus)
            .IsInEnum().WithMessage("ReadingStatus is invalid.");
    }
}
