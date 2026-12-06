using StackExchange.Redis;

namespace QuestionBank.Api.Infrastructure.Caching;

/// <summary>Cache-aside with JSON values (SRS 8.2). The Redis connection is registered in Program.cs.</summary>
public sealed class RedisCacheService(IConnectionMultiplexer redis, ILogger<RedisCacheService> logger) : ICacheService
{
    private readonly IConnectionMultiplexer _redis = redis;
    private readonly ILogger<RedisCacheService> _logger = logger;

    public Task<T> GetOrCreateAsync<T>(string key, TimeSpan ttl, Func<Task<T>> factory, CancellationToken ct = default)
    {
        // TODO: read the key (JsonDefaults.Options); on a miss call factory(), store with the TTL, return it.
        //       If Redis is down, log a warning and fall back to factory().
        throw new NotImplementedException();
    }

    public Task RemoveAsync(string key, CancellationToken ct = default)
    {
        // TODO
        throw new NotImplementedException();
    }
}
