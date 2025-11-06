namespace Shared.Business;

public class ActionHandlerFactory
{
    private readonly Dictionary<string, IActionHandler> _handlers;

    public ActionHandlerFactory(IEnumerable<IActionHandler> handlers)
    {
        _handlers = handlers.ToDictionary(h => h.Action, h => h);
    }

    public IActionHandler Resolve(string action)
    {
        if (_handlers.TryGetValue(action, out var handler))
            return handler;

        throw new InvalidOperationException($"No handler found for action {action}");
    }
}
