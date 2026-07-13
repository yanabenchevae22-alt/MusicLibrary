namespace MusicLibrary.Domain.Entities;

public class Artist
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Pseudonym { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public ICollection<TrackArtist> TrackArtists { get; set; } = new List<TrackArtist>();
}
