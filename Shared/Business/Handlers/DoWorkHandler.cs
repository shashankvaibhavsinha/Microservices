namespace Shared.Business.Handlers;

public class DoWorkHandler : IActionHandler
{
    public string Action => "DoWork";

    public Task<string> HandleAsync(string payload)
    {
        return Task.FromResult($"Work done on payload: {payload}");
    }
}
