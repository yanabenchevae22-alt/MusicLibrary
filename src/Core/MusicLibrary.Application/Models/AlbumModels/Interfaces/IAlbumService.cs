using System.Collections.Generic;
using MusicLibrary.Application.Models.AlbumModels.Dtos;

namespace MusicLibrary.Application.Models.AlbumModels.Interfaces;

public interface IAlbumService
{
    IEnumerable<AlbumDto> GetAll();
    AlbumDto GetById(int id);
    AlbumDto Add(CreateAlbumDto dto);
    AlbumDto Update(AlbumDto dto);
    void Delete(int id);
    IEnumerable<AlbumWithTracksDto> GetAlbumsByArtistWithTracks(int artistId);
}
