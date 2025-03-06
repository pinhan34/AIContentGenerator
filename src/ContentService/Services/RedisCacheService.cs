using System.Text.Json;
using StackExchange.Redis;

namespace ContentService.Services;

public class RedisCacheService : IRedisCacheService
{
    private readonly IConnectionMultiplexer _redis;

    public RedisCacheService(IConnectionMultiplexer redis)
    {
        _redis = redis;
    }

    public async Task<bool> IsCacheEmpty(string key)
    {
        var db = _redis.GetDatabase();
        return !await db.KeyExistsAsync(key);
    }

    public async Task SetCacheAsync<T>(string key, T value, TimeSpan? expiry = null) where T : class
    {
        var db = _redis.GetDatabase();
        var jsonString = JsonSerializer.Serialize(value);
        await db.StringSetAsync(key, jsonString, expiry);
    }

    public async Task<T?> GetCacheAsync<T>(string key) where T : class
    {
        var db = _redis.GetDatabase();
        var value = await db.StringGetAsync(key);
        if (value.IsNull)
            return null;
        return JsonSerializer.Deserialize<T>(value!);
    }
} 