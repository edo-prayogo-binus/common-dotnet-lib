using System;
using common_dotnet_lib.Models;
using FluentValidation;

namespace common_dotnet_lib.Validators;

public class BookValidator : AbstractValidator<Book>
{
    public BookValidator()
    {
        RuleFor(book => book.Title)
            .NotEmpty().WithMessage("The title is required.")
            .MaximumLength(100).WithMessage("The title must be less than 100 characters.");

        RuleFor(book => book.Author)
            .NotEmpty().WithMessage("The author is required.")
            .MaximumLength(50).WithMessage("The author name must be less than 50 characters.");

        RuleFor(book => book.ISBN)
            .NotEmpty().WithMessage("The ISBN is required.")
            .Length(13).WithMessage("The ISBN must be exactly 13 characters.");

        RuleFor(book => book.PublishedYear)
            .InclusiveBetween(1450, DateTime.Now.Year)
            .WithMessage($"Published year must be between 1450 and {DateTime.Now.Year}.");
    }
}