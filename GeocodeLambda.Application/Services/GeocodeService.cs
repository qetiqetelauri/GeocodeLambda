using GeocodeLambda.Application.Abstractions;
using GeocodeLambda.Application.Models;
using Microsoft.Extensions.Logging;

namespace GeocodeLambda.Application.Services;

public sealed class GeocodeService
{
    private readonly ICacheRepository _cache;
    private readonly IGeocodeClient _client;
    private readonly ILogger<GeocodeService> _logger;
    private readonly int _ttlDays;

    public GeocodeService(
        ICacheRepository cache,
        IGeocodeClient client,
        ILogger<GeocodeService> logger,
        IGeocodeCachePolicy policy)
    {
        _cache = cache;
        _client = client;
        _logger = logger;

        var ttl = policy.CacheTtlDays;
        _ttlDays = ttl <= 0 ? 30 : ttl;
    }

    public async Task<(string Json, bool CacheHit, string CacheKey)> GetGeocodeAsync(string address, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("address is required", nameof(address));

        var cacheKey = AddressKey.BuildCacheKey(address);
        var nowEpoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        var cached = await _cache.GetAsync(cacheKey, ct);
        if (cached is not null && cached.ExpiresAtEpoch > nowEpoch && !string.IsNullOrWhiteSpace(cached.ResponseJson))
        {
            _logger.LogInformation("Cache hit for key={CacheKey}", cacheKey);
            return (cached.ResponseJson, true, cacheKey);
        }

        _logger.LogInformation("Cache miss for key={CacheKey}", cacheKey);

        var json = await _client.GetFullResponseJsonAsync(address, ct);

        var entry = new CacheEntry
        {
            Pk = cacheKey,
            Address = address.Trim(),
            ResponseJson = json,
            CreatedAtUtc = DateTimeOffset.UtcNow.ToString("O"),
            ExpiresAtEpoch = DateTimeOffset.UtcNow.AddDays(_ttlDays).ToUnixTimeSeconds()
        };

        await _cache.PutAsync(entry, ct);

        return (json, false, cacheKey);
    }
}
