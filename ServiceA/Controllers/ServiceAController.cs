using Microsoft.AspNetCore.Mvc;
using Shared.Messaging;
using Shared.Models;

namespace ServiceA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceAController : ControllerBase
{
    private readonly KafkaProducer _producer;

    public ServiceAController(KafkaProducer producer)
    {
        _producer = producer;
    }

    [HttpPost("call-serviceb")]
    public async Task<IActionResult> CallServiceB(string action, string payload)
    {
        var message = new ServiceMessage
        {
            Service = "ServiceB",
            Action = action,
            Payload = payload
        };

        await _producer.ProduceAsync("serviceB.requests", message);
        return Ok($"Request sent to ServiceB with action {action}");
    }
}
