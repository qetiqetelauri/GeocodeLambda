using Amazon.DynamoDBv2;
using GeocodeLambda.Application.Abstractions;
using GeocodeLambda.Infrastructure.DynamoDb;
using GeocodeLambda.Infrastructure.Google;
using GeocodeLambda.Infrastructure.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GeocodeLambda.Infrastructure;

public static class DependencyInjection
{
    private sealed class EnvGeocodeCachePolicy : IGeocodeCachePolicy
    {
        public int CacheTtlDays { get; }

        public EnvGeocodeCachePolicy(int cacheTtlDays)
            => CacheTtlDays = cacheTtlDays;
    }

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = new GeocodeSettings
        {
            TableName = configuration["DDB_TABLE_NAME"] ?? "GeocodeCache",
            GoogleApiKey = configuration["GOOGLE_GEOCODE_API_KEY"] ?? string.Empty,
            CacheTtlDays = int.TryParse(configuration["CACHE_TTL_DAYS"], out var days) ? days : 30
        };

        services.AddSingleton(settings);

        services.AddAWSService<IAmazonDynamoDB>();

        services.AddSingleton<ICacheRepository>(sp =>
        {
            var ddb = sp.GetRequiredService<IAmazonDynamoDB>();
            return new DynamoDbCacheRepository(ddb, settings.TableName);
        });

        services.AddHttpClient("GoogleGeocode");

        services.AddTransient<IGeocodeClient>(sp =>
        {
            var httpFactory = sp.GetRequiredService<IHttpClientFactory>();
            var http = httpFactory.CreateClient("GoogleGeocode");

            var s = sp.GetRequiredService<GeocodeSettings>();
            var logger = sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<GoogleGeocodeClient>>();

            return new GoogleGeocodeClient(http, s.GoogleApiKey, logger);
        });


        services.AddSingleton<IGeocodeCachePolicy>(_ => new EnvGeocodeCachePolicy(settings.CacheTtlDays));

        return services;
    }
}
