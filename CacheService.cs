public sealed class CacheService
{
    private static readonly CacheService instance = new CacheService();

    private readonly Dictionary<string, object> cache = new Dictionary<string, object>();

    private CacheService() { }

    public static CacheService Instance => instance;

    public void Add(string key, object value)
    {
        cache[key] = value;
    }

    public object? Get(string key)
    {
        cache.TryGetValue(key, out var value);
        return value;
    }
}