using AutoMapper;
using MusicLibrary.Application.Models.ArtistModels.Dtos;
using MusicLibrary.Application.Models.ArtistModels.Interfaces;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Application.Services;

public class ArtistService : IArtistService
{
    private readonly IArtistRepository _artistRepository;
    private readonly IMapper _mapper;

    public ArtistService(IArtistRepository artistRepository, IMapper mapper)
    {
        _artistRepository = artistRepository;
        _mapper = mapper;
    }

    public IEnumerable<ArtistDto> GetAll()
    {
        return _artistRepository.GetAll().Select(entity => _mapper.Map<ArtistDto>(entity));
    }

    public ArtistDto GetById(int id)
    {
        return _mapper.Map<ArtistDto>(_artistRepository.GetById(id));
    }

    public ArtistDto Add(CreateArtistDto dto)
    {
        var entity = _mapper.Map<Artist>(dto);
        return _mapper.Map<ArtistDto>(_artistRepository.Add(entity));
    }

    public ArtistDto Update(ArtistDto dto)
    {
        var entity = _mapper.Map<Artist>(dto);
        return _mapper.Map<ArtistDto>(_artistRepository.Update(entity));
    }

    public void Delete(int id)
    {
        _artistRepository.Delete(id);
    }
}
