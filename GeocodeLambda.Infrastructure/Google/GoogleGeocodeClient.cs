using System.Net;
using GeocodeLambda.Application.Abstractions;
using Microsoft.Extensions.Logging;

namespace GeocodeLambda.Infrastructure.Google;

public sealed class GoogleGeocodeClient : IGeocodeClient
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly ILogger<GoogleGeocodeClient> _logger;

    public GoogleGeocodeClient(HttpClient http, string apiKey, ILogger<GoogleGeocodeClient> logger)
    {
        _http = http;
        _apiKey = apiKey ?? string.Empty;
        _logger = logger;
    }

    public async Task<string> GetFullResponseJsonAsync(string address, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_apiKey))
            throw new InvalidOperationException("GOOGLE_GEOCODE_API_KEY is missing.");

        var encoded = WebUtility.UrlEncode(address);
        var url = $"https://maps.googleapis.com/maps/api/geocode/json?address={encoded}&key={_apiKey}";

        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        using var resp = await _http.SendAsync(req, ct);

        var body = await resp.Content.ReadAsStringAsync(ct);

        if (!resp.IsSuccessStatusCode)
        {
            _logger.LogError("Google geocode failed. Status={StatusCode} Body={Body}", (int)resp.StatusCode, body);
            throw new HttpRequestException($"Google geocode failed with status {(int)resp.StatusCode}");
        }

        return body;
    }
}
