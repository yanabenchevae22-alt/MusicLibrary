using FluentValidation;
using MusicLibrary.Application.Models.ArtistModels.Dtos;

namespace MusicLibrary.Application.Helpers.Validators.ArtistValidators;

public class CreateArtistDtoValidator : AbstractValidator<CreateArtistDto>
{
    public CreateArtistDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Artist name is required.")
            .Must(name => !string.IsNullOrWhiteSpace(name) &&
                name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Any())
            .WithMessage("Artist name must contain at least one word.");

        RuleFor(x => x.Genre)
            .NotEmpty()
            .WithMessage("Genre is required.")
            .Must(genre => !string.IsNullOrWhiteSpace(genre) &&
                genre.Split(' ', StringSplitOptions.RemoveEmptyEntries).Any())
            .WithMessage("Genre must contain at least one meaningful word.");
    }
}
