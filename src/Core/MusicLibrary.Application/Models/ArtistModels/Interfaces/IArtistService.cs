using System.Collections.Generic;
using MusicLibrary.Application.Models.ArtistModels.Dtos;

namespace MusicLibrary.Application.Models.ArtistModels.Interfaces;

public interface IArtistService
{
    IEnumerable<ArtistDto> GetAll();
    ArtistDto GetById(int id);
    ArtistDto Add(CreateArtistDto dto);
    ArtistDto Update(ArtistDto dto);
    void Delete(int id);
}
