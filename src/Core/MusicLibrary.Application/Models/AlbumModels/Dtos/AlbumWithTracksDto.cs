using MusicLibrary.Application.Models.TrackModels.Dtos;

namespace MusicLibrary.Application.Models.AlbumModels.Dtos;

public class AlbumWithTracksDto
{
    public int Id { get; set; }
    public string Title { get; set; } 
    public int ArtistId { get; set; }
    public List<TrackDto> Tracks { get; set; } = new();
}
