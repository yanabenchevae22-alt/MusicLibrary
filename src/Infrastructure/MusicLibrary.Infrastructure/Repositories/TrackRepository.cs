using MusicLibrary.Application.Models.TrackModels.Interfaces;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Infrastructure.Repositories;

public class TrackRepository : ITrackRepository
{
    private static readonly List<Track> Tracks = new()
    {
        new Track { Id = 1, Title = "Night Shift", Duration = 210, AlbumId = 1, Genre = Domain.Enums.TrackGenre.Pop, Album = new Album { Id = 1, Title = "Midnight Echoes", ArtistId = 1 } },
        new Track { Id = 2, Title = "Neon Dreams", Duration = 240, AlbumId = 2, Genre = Domain.Enums.TrackGenre.Electronic, Album = new Album { Id = 2, Title = "Neon Skyline", ArtistId = 2 } }
    };

    public IEnumerable<Track> GetAll() => Tracks;

    public Track GetById(int id) => Tracks.SingleOrDefault(t => t.Id == id) ?? throw new KeyNotFoundException($"Track {id} was not found.");

    public Track Add(Track entity)
    {
        entity.Id = Tracks.Count > 0 ? Tracks.Max(t => t.Id) + 1 : 1;
        Tracks.Add(entity);
        return entity;
    }

    public Track Update(Track entity)
    {
        var existing = GetById(entity.Id);
        existing.Title = entity.Title;
        existing.Duration = entity.Duration;
        existing.AlbumId = entity.AlbumId;
        existing.Genre = entity.Genre;
        return existing;
    }

    public void Delete(int id)
    {
        var track = Tracks.SingleOrDefault(t => t.Id == id);
        if (track is not null)
        {
            Tracks.Remove(track);
        }
    }

    public IEnumerable<Track> GetTracksByGenreAcrossAlbums(string genre) => Tracks.Where(t => string.Equals(t.Genre?.ToString(), genre, StringComparison.OrdinalIgnoreCase));
}
