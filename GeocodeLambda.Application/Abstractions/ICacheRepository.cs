using GeocodeLambda.Application.Models;

namespace GeocodeLambda.Application.Abstractions;

public interface ICacheRepository
{
    Task<CacheEntry?> GetAsync(string pk, CancellationToken ct);
    Task PutAsync(CacheEntry entry, CancellationToken ct);
}
