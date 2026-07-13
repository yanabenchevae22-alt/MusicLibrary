using AutoMapper;
using MusicLibrary.Application.Models.ArtistModels.Dtos;
using MusicLibrary.Domain.Entities;

namespace MusicLibrary.Application.Helpers.Profiles;

public class ArtistProfile : Profile
{
    public ArtistProfile()
    {
        CreateMap<Artist, ArtistDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => string.Join(" ", new[] { src.FirstName, src.LastName }.Where(x => !string.IsNullOrWhiteSpace(x))).Trim()))
            .ForMember(dest => dest.Genre, opt => opt.MapFrom(src => src.Pseudonym));

        CreateMap<ArtistDto, Artist>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.LastName, opt => opt.Ignore())
            .ForMember(dest => dest.Pseudonym, opt => opt.Ignore())
            .ForMember(dest => dest.Country, opt => opt.Ignore());

        CreateMap<CreateArtistDto, Artist>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Name))
            .ForMember(dest => dest.LastName, opt => opt.Ignore())
            .ForMember(dest => dest.Pseudonym, opt => opt.Ignore())
            .ForMember(dest => dest.Country, opt => opt.Ignore());
    }
}
