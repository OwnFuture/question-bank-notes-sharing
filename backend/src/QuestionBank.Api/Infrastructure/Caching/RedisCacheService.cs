using System.Text.Json;
using StackExchange.Redis;

namespace QuestionBank.Api.Infrastructure.Caching;

/// <summary>Cache-aside with JSON values (SRS 8.2). The Redis connection is registered in Program.cs.</summary>
public sealed class RedisCacheService(IConnectionMultiplexer redis, ILogger<RedisCacheService> logger) : ICacheService
{
    private readonly IConnectionMultiplexer _redis = redis;
    private readonly ILogger<RedisCacheService> _logger = logger;

    public async Task<T> GetOrCreateAsync<T>(string key, TimeSpan ttl, Func<Task<T>> factory, CancellationToken ct = default)
    {
        var cache = _redis.GetDatabase();

        // ১. আগে Redis-এ খুঁজি
        try
        {
            var cached = await cache.StringGetAsync(key);
            if (cached.HasValue)
            {
                var value = JsonSerializer.Deserialize<T>((string)cached!, JsonDefaults.Options);
                if (value is not null)
                {
                    _logger.LogInformation("Cache HIT: {Key}", key);
                    return value;
                }
            }
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            // Redis বন্ধ থাকলে অ্যাপ থামবে না, সরাসরি DB থেকে আনবে
            _logger.LogWarning(ex, "Redis unavailable, reading {Key} from the source", key);
            return await factory();
        }
        catch (JsonException ex)
        {
            // cache-এর ভেতরের লেখা নষ্ট হলে miss ধরে নতুন করে আনি
            _logger.LogWarning(ex, "Cached value for {Key} could not be read", key);
        }

        // ২. না পেলে (miss) DB থেকে এনে Redis-এ রাখি
        _logger.LogInformation("Cache MISS: {Key}", key);
        var created = await factory();

        try
        {
            var json = JsonSerializer.Serialize(created, JsonDefaults.Options);
            await cache.StringSetAsync(key, json, ttl);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            _logger.LogWarning(ex, "Could not store {Key} in Redis", key);
        }

        return created;
    }

    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        try
        {
            await _redis.GetDatabase().KeyDeleteAsync(key);
            _logger.LogInformation("Cache REMOVED: {Key}", key);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            _logger.LogWarning(ex, "Could not remove {Key} from Redis", key);
        }
    }
}
