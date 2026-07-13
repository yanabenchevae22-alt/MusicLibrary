using AutoMapper;
using MusicLibrary.Application.Models.TrackModels.Dtos;
using MusicLibrary.Application.Models.TrackModels.Interfaces;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Application.Services;

public class TrackService : ITrackService
{
    private readonly ITrackRepository _trackRepository;
    private readonly IMapper _mapper;

    public TrackService(ITrackRepository trackRepository, IMapper mapper)
    {
        _trackRepository = trackRepository;
        _mapper = mapper;
    }

    public IEnumerable<TrackDto> GetAll()
    {
        return _trackRepository.GetAll().Select(entity => _mapper.Map<TrackDto>(entity));
    }

    public TrackDto GetById(int id)
    {
        return _mapper.Map<TrackDto>(_trackRepository.GetById(id));
    }

    public TrackDto Add(CreateTrackDto dto)
    {
        var entity = _mapper.Map<Track>(dto);
        return _mapper.Map<TrackDto>(_trackRepository.Add(entity));
    }

    public TrackDto Update(TrackDto dto)
    {
        var entity = _mapper.Map<Track>(dto);
        return _mapper.Map<TrackDto>(_trackRepository.Update(entity));
    }

    public void Delete(int id)
    {
        _trackRepository.Delete(id);
    }

    public IEnumerable<TrackWithAlbumDto> GetTracksByGenreAcrossAlbums(string genre)
    {
        return _trackRepository.GetTracksByGenreAcrossAlbums(genre)
            .Select(track => new TrackWithAlbumDto
            {
                Id = track.Id,
                Title = track.Title,
                Duration = track.Duration,
                Genre = track.Genre?.ToString() ?? string.Empty,
                AlbumId = track.AlbumId,
                AlbumTitle = track.Album?.Title ?? string.Empty
            });
    }
}
