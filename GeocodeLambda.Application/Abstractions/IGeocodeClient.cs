namespace GeocodeLambda.Application.Abstractions;

public interface IGeocodeClient
{
    Task<string> GetFullResponseJsonAsync(string address, CancellationToken ct);
}
