using System.Collections.Generic;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Application.Models.ArtistModels.Interfaces;

public interface IArtistRepository
{
    IEnumerable<Artist> GetAll();
    Artist GetById(int id);
    Artist Add(Artist entity);
    Artist Update(Artist entity);
    void Delete(int id);
}
