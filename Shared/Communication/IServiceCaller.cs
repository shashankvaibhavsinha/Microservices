using System.Threading.Tasks;

namespace Shared.Communication
{
    public interface IServiceCaller
    {
        Task<string> CallAsync(string serviceName, string path);
    }
}
