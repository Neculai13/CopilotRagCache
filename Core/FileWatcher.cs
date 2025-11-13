using System.Diagnostics.Contracts;

namespace CopilotRagCache.Core;
public class FileWatcher
{
    private readonly FileSystemWatcher _watcher;
    private readonly EventBus _bus;

    public FileWatcher(EventBus bus, string path)
    {
        _bus = bus;
        _watcher = new FileSystemWatcher(path, "*.xlsx")
        {
            IncludeSubdirectories = true,
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.FileName
        };
        _watcher.Changed += (s, e) => _bus.Publish(new Contracts.FileUpdatedEvent(e.FullPath));
        _watcher.Renamed += (s, e) => _bus.Publish(new Contracts.FileUpdatedEvent(e.FullPath));
        _watcher.Created += (s, e) => _bus.Publish(new Contracts.FileUpdatedEvent(e.FullPath));
    }

    public void Start() => _watcher.EnableRaisingEvents = true;
}
