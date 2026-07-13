using System.Collections.Generic;
using MusicLibrary.Application.Models.TrackModels.Dtos;

namespace MusicLibrary.Application.Models.TrackModels.Interfaces;

public interface ITrackService
{
    IEnumerable<TrackDto> GetAll();
    TrackDto GetById(int id);
    TrackDto Add(CreateTrackDto dto);
    TrackDto Update(TrackDto dto);
    void Delete(int id);
    IEnumerable<TrackWithAlbumDto> GetTracksByGenreAcrossAlbums(string genre);
}
