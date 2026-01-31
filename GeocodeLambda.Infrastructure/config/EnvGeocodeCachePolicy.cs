using GeocodeLambda.Application.Abstractions;

namespace GeocodeLambda.Infrastructure.Config;

public sealed class EnvGeocodeCachePolicy : IGeocodeCachePolicy
{
    public int CacheTtlDays { get; }

    public EnvGeocodeCachePolicy(int cacheTtlDays)
        => CacheTtlDays = cacheTtlDays;
}
