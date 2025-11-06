namespace Shared.Business;

public interface IActionHandler
{
    string Action { get; }
    Task<string> HandleAsync(string payload);
}
