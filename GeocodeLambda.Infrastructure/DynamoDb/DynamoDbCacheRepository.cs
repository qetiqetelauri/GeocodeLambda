using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using GeocodeLambda.Application.Abstractions;
using GeocodeLambda.Application.Models;

namespace GeocodeLambda.Infrastructure.DynamoDb;

public sealed class DynamoDbCacheRepository : ICacheRepository
{
    private readonly IAmazonDynamoDB _ddb;
    private readonly string _tableName;

    public DynamoDbCacheRepository(IAmazonDynamoDB ddb, string tableName)
    {
        _ddb = ddb;
        _tableName = string.IsNullOrWhiteSpace(tableName) ? "GeocodeCache" : tableName;
    }

    public async Task<CacheEntry?> GetAsync(string pk, CancellationToken ct)
    {
        var resp = await _ddb.GetItemAsync(new GetItemRequest
        {
            TableName = _tableName,
            Key = new Dictionary<string, AttributeValue>
            {
                ["pk"] = new AttributeValue { S = pk }
            },
            ConsistentRead = false
        }, ct);

        if (resp.Item is null || resp.Item.Count == 0) return null;

        var item = resp.Item;

        return new CacheEntry
        {
            Pk = item["pk"].S,
            Address = item.TryGetValue("address", out var a) ? a.S : string.Empty,
            ResponseJson = item.TryGetValue("responseJson", out var r) ? r.S : string.Empty,
            CreatedAtUtc = item.TryGetValue("createdAtUtc", out var c) ? c.S : string.Empty,
            ExpiresAtEpoch = item.TryGetValue("expiresAtEpoch", out var e) && long.TryParse(e.N, out var n) ? n : 0
        };
    }

    public async Task PutAsync(CacheEntry entry, CancellationToken ct)
    {
        var req = new PutItemRequest
        {
            TableName = _tableName,
            Item = new Dictionary<string, AttributeValue>
            {
                ["pk"] = new AttributeValue { S = entry.Pk },
                ["address"] = new AttributeValue { S = entry.Address },
                ["responseJson"] = new AttributeValue { S = entry.ResponseJson },
                ["createdAtUtc"] = new AttributeValue { S = entry.CreatedAtUtc },
                ["expiresAtEpoch"] = new AttributeValue { N = entry.ExpiresAtEpoch.ToString() }
            }
        };

        await _ddb.PutItemAsync(req, ct);
    }
}
