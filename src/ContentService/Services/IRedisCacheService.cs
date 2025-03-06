using StackExchange.Redis;

namespace ContentService.Services;

public interface IRedisCacheService
{
    Task<bool> IsCacheEmpty(string key);
    Task SetCacheAsync<T>(string key, T value, TimeSpan? expiry = null) where T : class;
    Task<T?> GetCacheAsync<T>(string key) where T : class;
}
