namespace Shared.Business.Handlers;

public class StatusCheckHandler : IActionHandler
{
    public string Action => "StatusCheck";

    public Task<string> HandleAsync(string payload)
    {
        return Task.FromResult("ServiceB is healthy ✅");
    }
}
