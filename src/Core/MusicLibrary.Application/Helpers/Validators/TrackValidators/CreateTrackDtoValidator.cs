using FluentValidation;
using MusicLibrary.Application.Models.TrackModels.Dtos;

namespace MusicLibrary.Application.Helpers.Validators.TrackValidators;

public class CreateTrackDtoValidator : AbstractValidator<CreateTrackDto>
{
    public CreateTrackDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Track title is required.")
            .Must(title => !string.IsNullOrWhiteSpace(title) &&
                title.Split(' ', StringSplitOptions.RemoveEmptyEntries).Any())
            .WithMessage("Track title must contain at least one meaningful word.");

        RuleFor(x => x.Duration)
            .GreaterThan(0)
            .WithMessage("Duration must be greater than zero.");

        RuleFor(x => x.Genre)
            .NotEmpty()
            .WithMessage("Genre is required.")
            .Must(genre => !string.IsNullOrWhiteSpace(genre) &&
                genre.Split(' ', StringSplitOptions.RemoveEmptyEntries).Any())
            .WithMessage("Genre must contain at least one meaningful word.");

        RuleFor(x => x.ArtistId)
            .GreaterThanOrEqualTo(1)
            .WithMessage("Id must be a natural number.");
    }
}
