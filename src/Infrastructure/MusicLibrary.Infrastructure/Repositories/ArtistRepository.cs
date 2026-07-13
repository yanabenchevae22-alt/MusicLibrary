using MusicLibrary.Application.Models.ArtistModels.Interfaces;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Infrastructure.Repositories;

public class ArtistRepository : IArtistRepository
{
    private static readonly List<Artist> Artists = new()
    {
        new Artist { Id = 1, FirstName = "Ada", LastName = "Lovelace", Pseudonym = "Ada V", Country = "UK" },
        new Artist { Id = 2, FirstName = "Linus", LastName = "Torvalds", Pseudonym = "L.T.", Country = "FI" }
    };

    public IEnumerable<Artist> GetAll() => Artists;

    public Artist GetById(int id) => Artists.SingleOrDefault(a => a.Id == id) ?? throw new KeyNotFoundException($"Artist {id} was not found.");

    public Artist Add(Artist entity)
    {
        entity.Id = Artists.Count > 0 ? Artists.Max(a => a.Id) + 1 : 1;
        Artists.Add(entity);
        return entity;
    }

    public Artist Update(Artist entity)
    {
        var existing = GetById(entity.Id);
        existing.FirstName = entity.FirstName;
        existing.LastName = entity.LastName;
        existing.Pseudonym = entity.Pseudonym;
        existing.Country = entity.Country;
        return existing;
    }

    public void Delete(int id)
    {
        var artist = Artists.SingleOrDefault(a => a.Id == id);
        if (artist is not null)
        {
            Artists.Remove(artist);
        }
    }
}
