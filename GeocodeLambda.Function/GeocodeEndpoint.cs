using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using GeocodeLambda.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GeocodeLambda.Function;

internal sealed class GeocodeEndpoint
{
    private readonly IServiceProvider _provider;

    public GeocodeEndpoint(IServiceProvider provider)
    {
        _provider = provider;
    }

    public async Task<APIGatewayHttpApiV2ProxyResponse> HandleAsync(
        APIGatewayHttpApiV2ProxyRequest request,
        ILambdaContext context)
    {
        if (!LambdaRequestUtils.IsGeocodeRoute(request))
            return HttpResponseFactory.NotFound();

        var address = LambdaRequestUtils.TryGetQueryParam(request, "address");

        if (string.IsNullOrWhiteSpace(address))
            return HttpResponseFactory.BadRequest("address query parameter is required");

        address = Uri.UnescapeDataString(address);

        var service = _provider.GetRequiredService<GeocodeService>();

        try
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();

            var (json, cacheHit, key) =
                await service.GetGeocodeAsync(address, CancellationToken.None);

            sw.Stop();

            context.Logger.LogInformation(
                "Geocode success | address={Address} | cacheHit={CacheHit} | key={Key} | elapsedMs={ElapsedMs}",
                address, cacheHit, key, sw.ElapsedMilliseconds);

            return HttpResponseFactory.OkJson(json);
        }
        catch (ArgumentException ex)
        {
            context.Logger.LogWarning(ex, "Invalid request");
            return HttpResponseFactory.BadRequest(ex.Message);
        }
        catch (HttpRequestException ex)
        {
            context.Logger.LogError(ex, "Google Geocode API failed");
            return HttpResponseFactory.Problem(502, "Upstream geocoding service failed");
        }
        catch (Exception ex)
        {
            context.Logger.LogError(ex, "Unhandled error");
            return HttpResponseFactory.Problem(500, "Internal server error");
        }
    }
}
