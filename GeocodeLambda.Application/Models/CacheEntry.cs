namespace GeocodeLambda.Application.Models;

public sealed class CacheEntry
{
    public required string Pk { get; init; }
    public required string Address { get; init; }
    public required string ResponseJson { get; init; }
    public required string CreatedAtUtc { get; init; }
    public required long ExpiresAtEpoch { get; init; }
}
