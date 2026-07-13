using MusicLibrary.Application.Models.ArtistModels.Dtos;

namespace MusicLibrary.Application.Models.AlbumModels.Dtos;

public class AlbumDto
{
    public int Id { get; set; }
    public string Title { get; set; } 
    public ArtistDto Artist { get; set; } = new();
    public int ArtistId { get; set; }
}
