using GeocodeLambda.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GeocodeLambda.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddTransient<GeocodeService>();
        return services;
    }
}
