using Amazon.Lambda.APIGatewayEvents;

namespace GeocodeLambda.Function;

internal static class HttpResponseFactory
{
    public static APIGatewayHttpApiV2ProxyResponse OkJson(string json)
        => new()
        {
            StatusCode = 200,
            Body = json,
            Headers = JsonHeaders()
        };

    public static APIGatewayHttpApiV2ProxyResponse BadRequest(string message)
        => new()
        {
            StatusCode = 400,
            Body = $$"""{"error":"{{message}}"}""",
            Headers = JsonHeaders()
        };

    public static APIGatewayHttpApiV2ProxyResponse NotFound()
        => new()
        {
            StatusCode = 404,
            Body = """{"error":"Not found"}""",
            Headers = JsonHeaders()
        };

    public static APIGatewayHttpApiV2ProxyResponse Problem(int statusCode, string message)
        => new()
        {
            StatusCode = statusCode,
            Body = $$"""{"error":"{{message}}"}""",
            Headers = JsonHeaders()
        };

    private static Dictionary<string, string> JsonHeaders()
        => new()
        {
            ["Content-Type"] = "application/json",
            ["Cache-Control"] = "no-store"
        };
}
