using CopilotRagCache.Contracts;
using CopilotRagCache.Core;
using System.Collections.Concurrent;

namespace CopilotRagCache;

public class CacheManager
{
    private readonly ConcurrentDictionary<string, object> _cache = new();
    private readonly EventBus _bus;

    public CacheManager(EventBus bus)
    {
        _bus = bus;
        _bus.Subscribe<FileUpdatedEvent>(OnFileUpdated);
    }

    /// <summary>
    /// Generic cache accessor. If key exists, returns cached value.
    /// Otherwise executes the factory delegate and caches the result.
    /// </summary>
    public async Task<T> GetAsync<T>(string key, Func<string, Task<T>> factory)
    {
        if (_cache.TryGetValue(key, out var existing) && existing is T value)
            return value;

        var created = await factory(key);
        _cache[key] = created!;
        return created;
    }

    /// <summary>
    /// Clears the entire cache (used on file changes).
    /// </summary>
    public void Clear()
    {
        _cache.Clear();
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("[Cache] Cleared all cached contexts due to file update.");
        Console.ResetColor();
    }

    private void OnFileUpdated(FileUpdatedEvent e)
    {
        Clear();
    }
}
