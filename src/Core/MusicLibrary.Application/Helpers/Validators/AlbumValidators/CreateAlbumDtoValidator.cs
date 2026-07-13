using FluentValidation;
using MusicLibrary.Application.Models.AlbumModels.Dtos;

namespace MusicLibrary.Application.Helpers.Validators.AlbumValidators;

public class CreateAlbumDtoValidator : AbstractValidator<CreateAlbumDto>
{
    public CreateAlbumDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Album title is required.")
            .Must(title => !string.IsNullOrWhiteSpace(title) &&
                title.Split(' ', StringSplitOptions.RemoveEmptyEntries).Any())
            .WithMessage("Album title must contain at least one meaningful word.");

        RuleFor(x => x.ReleaseYear)
            .InclusiveBetween(1900, DateTime.UtcNow.Year)
            .WithMessage($"Release year must be between 1900 and {DateTime.UtcNow.Year}.");
    }
}
