namespace MusicLibrary.Application.Models.TrackModels.Dtos;

public class CreateTrackDto
{
    public string Title { get; set; } = string.Empty;
    public int Duration { get; set; }
    public string Genre { get; set; } = string.Empty;
    public int ArtistId { get; set; }
}
