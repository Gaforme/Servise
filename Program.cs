class Program
{
    static void Main(string[] args)
    {
        var cache1 = CacheService.Instance;
        cache1.Add("item1", "This is a cached item.");

        var cache2 = CacheService.Instance;

        var cachedItem = cache2.Get("item1");

        Console.WriteLine($"Cached Item: {cachedItem}");

        bool areSameInstance = object.ReferenceEquals(cache1, cache2);
        Console.WriteLine($"Are both cache instances the same? {areSameInstance}");
    }
}