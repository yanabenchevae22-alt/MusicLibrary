using System.Collections.Generic;

namespace MusicLibrary.Domain.Entities;

public class Album
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int ReleaseDate { get; set; }
    public int ArtistId { get; set; }
    public List<Track> Tracks { get; set; } = new();
}
