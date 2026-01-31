using Amazon.Lambda.Core;
using Amazon.Lambda.APIGatewayEvents;

[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace GeocodeLambda.Function;

public sealed class Function
{
    private static readonly GeocodeEndpoint _endpoint = LambdaStartup.BuildEndpoint();

    public Task<APIGatewayHttpApiV2ProxyResponse> FunctionHandler(
        APIGatewayHttpApiV2ProxyRequest request,
        ILambdaContext context)
        => _endpoint.HandleAsync(request, context);
}
