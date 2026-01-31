namespace GeocodeLambda.Infrastructure.Settings;

public sealed class GeocodeSettings
{
    public string TableName { get; set; } = "GeocodeCache";
    public string GoogleApiKey { get; set; } = string.Empty;
    public int CacheTtlDays { get; set; } = 30;
}
