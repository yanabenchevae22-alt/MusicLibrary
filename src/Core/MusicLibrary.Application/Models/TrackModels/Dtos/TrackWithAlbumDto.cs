namespace MusicLibrary.Application.Models.TrackModels.Dtos;

public class TrackWithAlbumDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Duration { get; set; }
    public string Genre { get; set; } = string.Empty;
    public int AlbumId { get; set; }
    public string AlbumTitle { get; set; } = string.Empty;
}
