using GeocodeLambda.Application;
using GeocodeLambda.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GeocodeLambda.Function;

internal static class LambdaStartup
{
    public static GeocodeEndpoint BuildEndpoint()
    {
        var configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables()
            .Build();

        var services = new ServiceCollection();
        services.AddApplication();
        services.AddInfrastructure(configuration);

        var provider = services.BuildServiceProvider();

        return new GeocodeEndpoint(provider);
    }
}
