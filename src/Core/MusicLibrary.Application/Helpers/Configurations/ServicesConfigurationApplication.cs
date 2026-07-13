using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MusicLibrary.Application.Models.AlbumModels.Interfaces;
using MusicLibrary.Application.Models.ArtistModels.Interfaces;
using MusicLibrary.Application.Models.TrackModels.Interfaces;
using MusicLibrary.Application.Services;

namespace MusicLibrary.Application.Helpers.Configurations;

public static class ServicesConfigurationApplication
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddAutoMapper(assembly);
        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<IAlbumService, AlbumService>();
        services.AddScoped<IArtistService, ArtistService>();
        services.AddScoped<ITrackService, TrackService>();

        return services;
    }
}
