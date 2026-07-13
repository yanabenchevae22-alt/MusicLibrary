using Microsoft.Extensions.DependencyInjection;
using MusicLibrary.Application.Models.AlbumModels.Interfaces;
using MusicLibrary.Application.Models.ArtistModels.Interfaces;
using MusicLibrary.Application.Models.TrackModels.Interfaces;
using MusicLibrary.Infrastructure.Repositories;

namespace MusicLibrary.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IAlbumRepository, AlbumRepository>();
        services.AddSingleton<IArtistRepository, ArtistRepository>();
        services.AddSingleton<ITrackRepository, TrackRepository>();

        return services;
    }
}
