using MusicLibrary.Domain.Enums;

namespace MusicLibrary.Domain.Entities;

public class Track
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Duration { get; set; }
    public int AlbumId { get; set; }
    public Album? Album { get; set; }
    public TrackGenre? Genre { get; set; }
    public ICollection<TrackArtist> TrackArtists { get; set; } = new List<TrackArtist>();
}
