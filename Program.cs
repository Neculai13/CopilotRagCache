using CopilotRagCache.Core;
using CopilotRagCache.Contracts;
using Microsoft.Extensions.Configuration;

namespace CopilotRagCache;
class Program
{
    static async Task Main()
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .Build();

        var apiKey = config["OpenAI:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("OpenAI API key missing from appsettings.json");

        var bus = new EventBus();
        var cache = new CacheManager(bus);
        var pluginsPath = Path.Combine(AppContext.BaseDirectory, "Plugins");
        var retrievers = RetrieverLoader.LoadAll(pluginsPath);


        var simulator = new CopilotSimulator(cache, retrievers, apiKey);

        var watcher = new FileWatcher(bus, @".\\");
        watcher.Start();

        await simulator.RunAsync();
    }

}
