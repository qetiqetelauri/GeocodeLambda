using Amazon.Lambda.APIGatewayEvents;

namespace GeocodeLambda.Function;

internal static class LambdaRequestUtils
{
    public static bool IsGeocodeRoute(APIGatewayHttpApiV2ProxyRequest request)
        => string.Equals(request.RawPath, "/Geocode", StringComparison.OrdinalIgnoreCase);

    public static string? TryGetQueryParam(APIGatewayHttpApiV2ProxyRequest request, string key)
    {
        if (request.QueryStringParameters != null &&
            request.QueryStringParameters.TryGetValue(key, out var value))
        {
            return value;
        }

        return null;
    }
}
