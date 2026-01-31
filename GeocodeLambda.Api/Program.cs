using Amazon.Lambda.AspNetCoreServer.Hosting;
using GeocodeLambda.Application;
using GeocodeLambda.Application.Services;
using GeocodeLambda.Infrastructure;
using Microsoft.AspNetCore.Http.HttpResults;

var builder = WebApplication.CreateBuilder(args);

// Ensure env vars are loaded (local + Lambda)
builder.Configuration.AddEnvironmentVariables();

// Logging: console -> CloudWatch in Lambda
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// IMPORTANT: Host ASP.NET Core inside AWS Lambda (Function URL / HTTP API v2)
builder.Services.AddAWSLambdaHosting(LambdaEventSource.HttpApi);

// DI
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Optional: very small startup validation (enterprise look)
ValidateRequiredConfig(app);

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/Geocode", async Task<IResult> (
    string? address,
    GeocodeService service,
    HttpContext ctx,
    CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(address))
        return Results.BadRequest(new { error = "address is required" });

    var correlationId = ctx.TraceIdentifier;

    using var _ = app.Logger.BeginScope(new Dictionary<string, object?>
    {
        ["correlationId"] = correlationId
    });

    try
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var (json, cacheHit, key) = await service.GetGeocodeAsync(address, ct);
        sw.Stop();

        app.Logger.LogInformation(
            "Geocode success cacheHit={CacheHit} key={Key} elapsedMs={ElapsedMs}",
            cacheHit, key, sw.ElapsedMilliseconds);

        return Results.Text(json, "application/json");
    }
    catch (ArgumentException ex)
    {
        app.Logger.LogWarning(ex, "Bad request");
        return Results.BadRequest(new { error = ex.Message, correlationId });
    }
    catch (HttpRequestException ex)
    {
        // Google call failed
        app.Logger.LogError(ex, "Upstream Google request failed");
        return Results.Problem(
            title: "Bad Gateway",
            detail: "Google geocode failed.",
            statusCode: StatusCodes.Status502BadGateway,
            extensions: new Dictionary<string, object?> { ["correlationId"] = correlationId });
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Unhandled error");
        return Results.Problem(
            title: "Internal Server Error",
            detail: "Internal server error.",
            statusCode: StatusCodes.Status500InternalServerError,
            extensions: new Dictionary<string, object?> { ["correlationId"] = correlationId });
    }
});

app.Run();

static void ValidateRequiredConfig(WebApplication app)
{
    // Do not log secrets; only validate presence
    var hasGoogleKey = !string.IsNullOrWhiteSpace(app.Configuration["GOOGLE_GEOCODE_API_KEY"]);
    var hasTable = !string.IsNullOrWhiteSpace(app.Configuration["DDB_TABLE_NAME"]);

    if (!hasGoogleKey || !hasTable)
    {
        app.Logger.LogWarning(
            "Config validation: GOOGLE_GEOCODE_API_KEY present={HasGoogleKey}, DDB_TABLE_NAME present={HasTable}",
            hasGoogleKey, hasTable);
    }
}
