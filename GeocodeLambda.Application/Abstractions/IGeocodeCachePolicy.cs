namespace GeocodeLambda.Application.Abstractions;

public interface IGeocodeCachePolicy
{
    int CacheTtlDays { get; }
}
