using System.Collections.Generic;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Application.Models.AlbumModels.Interfaces;

public interface IAlbumRepository
{
    IEnumerable<Album> GetAll();
    Album GetById(int id);
    Album Add(Album entity);
    Album Update(Album entity);
    void Delete(int id);
    IEnumerable<Album> GetAlbumsByArtistWithTracks(int artistId);
}
