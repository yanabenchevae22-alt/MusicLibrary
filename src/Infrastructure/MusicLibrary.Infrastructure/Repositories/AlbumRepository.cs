using MusicLibrary.Application.Models.AlbumModels.Interfaces;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Infrastructure.Repositories;

public class AlbumRepository : IAlbumRepository
{
    private static readonly List<Album> Albums = new()
    {
        new Album { Id = 1, Title = "Midnight Echoes", ArtistId = 1, ReleaseDate = 2022, Tracks = new List<Track> { new() { Id = 1, Title = "Night Shift", Duration = 210, Genre = Domain.Enums.TrackGenre.Pop, AlbumId = 1 } } },
        new Album { Id = 2, Title = "Neon Skyline", ArtistId = 2, ReleaseDate = 2023 }
    };

    public IEnumerable<Album> GetAll() => Albums;

    public Album GetById(int id) => Albums.SingleOrDefault(a => a.Id == id) ?? throw new KeyNotFoundException($"Album {id} was not found.");

    public Album Add(Album entity)
    {
        entity.Id = Albums.Count > 0 ? Albums.Max(a => a.Id) + 1 : 1;
        Albums.Add(entity);
        return entity;
    }

    public Album Update(Album entity)
    {
        var existing = GetById(entity.Id);
        existing.Title = entity.Title;
        existing.ArtistId = entity.ArtistId;
        existing.ReleaseDate = entity.ReleaseDate;
        return existing;
    }

    public void Delete(int id)
    {
        var album = Albums.SingleOrDefault(a => a.Id == id);
        if (album is not null)
        {
            Albums.Remove(album);
        }
    }

    public IEnumerable<Album> GetAlbumsByArtistWithTracks(int artistId) => Albums.Where(a => a.ArtistId == artistId);
}
