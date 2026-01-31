using System.Security.Cryptography;
using System.Text;

namespace GeocodeLambda.Application.Services;

public static class AddressKey
{
    public static string Normalize(string address)
    {
        if (address is null) return string.Empty;

        var trimmed = address.Trim();

        // collapse whitespace
        var parts = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var collapsed = string.Join(' ', parts);

        // normalize comma spacing: ", " and "," → ","
        var commaNormalized = collapsed.Replace(", ", ",").Replace(" ,", ",");

        return commaNormalized.ToUpperInvariant();
    }

    public static string Sha256Hex(string input)
    {
        var bytes = Encoding.UTF8.GetBytes(input);
        var hash = SHA256.HashData(bytes);

        var sb = new StringBuilder(hash.Length * 2);
        foreach (var b in hash)
            sb.Append(b.ToString("x2"));

        return sb.ToString();
    }

    public static string BuildCacheKey(string address)
        => Sha256Hex(Normalize(address));
}
