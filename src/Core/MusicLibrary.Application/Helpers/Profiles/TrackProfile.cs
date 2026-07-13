using AutoMapper;
using MusicLibrary.Application.Models.TrackModels.Dtos;
using MusicLibrary.Domain.Entities;
using MusicLibrary.Domain.Enums;

namespace MusicLibrary.Application.Helpers.Profiles;

public class TrackProfile : Profile
{
    public TrackProfile()
    {
        CreateMap<Track, TrackDto>();

        CreateMap<TrackDto, Track>()
            .ForMember(dest => dest.AlbumId, opt => opt.Ignore());

        CreateMap<CreateTrackDto, Track>()
            .ForMember(dest => dest.AlbumId, opt => opt.Ignore());
    }
}
