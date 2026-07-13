using System.Collections.Generic;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Application.Models.TrackModels.Interfaces;

public interface ITrackRepository
{
    IEnumerable<Track> GetAll();
    Track GetById(int id);
    Track Add(Track entity);
    Track Update(Track entity);
    void Delete(int id);
    IEnumerable<Track> GetTracksByGenreAcrossAlbums(string genre);
}
