namespace CopilotRagCache.Core;
public class EventBus
{
    private readonly List<object> _subs = new();
    public void Subscribe<T>(Action<T> handler) => _subs.Add(handler);
    public void Publish<T>(T evt)
    {
        foreach (var s in _subs.OfType<Action<T>>())
            s(evt);
    }
}
