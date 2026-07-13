using AutoMapper;
using MusicLibrary.Application.Models.AlbumModels.Dtos;
using MusicLibrary.Application.Models.ArtistModels.Dtos;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Application.Helpers.Profiles;

public class AlbumProfile : Profile
{
    public AlbumProfile()
    {
        CreateMap<Album, AlbumDto>()
            .ForMember(dest => dest.Artist, opt => opt.MapFrom(src => new ArtistDto { Id = src.ArtistId }))
            .ForMember(dest => dest.ArtistId, opt => opt.MapFrom(src => src.ArtistId));

        CreateMap<AlbumDto, Album>()
            .ForMember(dest => dest.ArtistId, opt => opt.MapFrom(src => src.ArtistId > 0 ? src.ArtistId : (src.Artist != null ? src.Artist.Id : 0)))
            .ForMember(dest => dest.ReleaseDate, opt => opt.Ignore());

        CreateMap<CreateAlbumDto, Album>()
            .ForMember(dest => dest.ReleaseDate, opt => opt.MapFrom(src => src.ReleaseYear))
            .ForMember(dest => dest.ArtistId, opt => opt.Ignore());
    }
}
