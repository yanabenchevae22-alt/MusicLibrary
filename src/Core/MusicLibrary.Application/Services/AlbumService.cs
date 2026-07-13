using AutoMapper;
using MusicLibrary.Application.Models.AlbumModels.Dtos;
using MusicLibrary.Application.Models.AlbumModels.Interfaces;
using MusicLibrary.Application.Models.TrackModels.Dtos;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Application.Services;

public class AlbumService : IAlbumService
{
    private readonly IAlbumRepository _albumRepository;
    private readonly IMapper _mapper;

    public AlbumService(IAlbumRepository albumRepository, IMapper mapper)
    {
        _albumRepository = albumRepository;
        _mapper = mapper;
    }

    public IEnumerable<AlbumDto> GetAll()
    {
        return _albumRepository.GetAll().Select(entity => _mapper.Map<AlbumDto>(entity));
    }

    public AlbumDto GetById(int id)
    {
        return _mapper.Map<AlbumDto>(_albumRepository.GetById(id));
    }

    public AlbumDto Add(CreateAlbumDto dto)
    {
        var entity = _mapper.Map<Album>(dto);
        return _mapper.Map<AlbumDto>(_albumRepository.Add(entity));
    }

    public AlbumDto Update(AlbumDto dto)
    {
        var entity = _mapper.Map<Album>(dto);
        return _mapper.Map<AlbumDto>(_albumRepository.Update(entity));
    }

    public void Delete(int id)
    {
        _albumRepository.Delete(id);
    }

    public IEnumerable<AlbumWithTracksDto> GetAlbumsByArtistWithTracks(int artistId)
    {
        return _albumRepository.GetAlbumsByArtistWithTracks(artistId)
            .Select(album => new AlbumWithTracksDto
            {
                Id = album.Id,
                Title = album.Title,
                ArtistId = album.ArtistId,
                Tracks = album.Tracks.Select(track => new TrackDto
                {
                    Id = track.Id,
                    Title = track.Title,
                    Duration = track.Duration,
                    Genre = track.Genre?.ToString() ?? string.Empty
                }).ToList()
            });
    }
}
