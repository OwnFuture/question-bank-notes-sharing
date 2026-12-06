namespace QuestionBank.Api.Infrastructure.Caching;

/// <summary>Cache-aside over Redis with JSON values (SRS 8.2).</summary>
public interface ICacheService
{
    Task<T> GetOrCreateAsync<T>(string key, TimeSpan ttl, Func<Task<T>> factory, CancellationToken ct = default);
    Task RemoveAsync(string key, CancellationToken ct = default);
}

public static class CacheKeys
{
    public const string CatalogTree = "catalog:tree";
    public static readonly TimeSpan CatalogTtl = TimeSpan.FromHours(1);

    public static string Popular(Guid courseId) => $"popular:{courseId}";
    public static readonly TimeSpan PopularTtl = TimeSpan.FromMinutes(15);
}
