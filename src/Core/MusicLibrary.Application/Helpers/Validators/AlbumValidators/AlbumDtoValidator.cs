using FluentValidation;
using MusicLibrary.Application.Models.AlbumModels.Dtos;

namespace MusicLibrary.Application.Helpers.Validators.AlbumValidators;

public class AlbumDtoValidator : AbstractValidator<AlbumDto>
{
    public AlbumDtoValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Id must be a natural number.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Album title is required.")
            .Must(title => !string.IsNullOrWhiteSpace(title) &&
                title.Split(' ', StringSplitOptions.RemoveEmptyEntries).Any())
            .WithMessage("Album title must contain at least one meaningful word.");

        RuleFor(x => x.Artist)
            .NotNull()
            .WithMessage("Artist is required.");

        RuleFor(x => x.ArtistId)
            .GreaterThanOrEqualTo(1)
            .WithMessage("ArtistId must be a natural number.");

        RuleFor(x => x.Artist)
            .Must(artist => artist is null || artist.Id >= 1)
            .WithMessage("ArtistId must be a natural number.");
    }
}
