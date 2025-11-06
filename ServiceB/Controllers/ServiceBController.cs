using Microsoft.AspNetCore.Mvc;
using Shared.Messaging;
using Shared.Models;

namespace ServiceB.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiceBController : ControllerBase
{
    private readonly KafkaProducer _producer;

    public ServiceBController(KafkaProducer producer)
    {
        _producer = producer;
    }

    [HttpPost("call-servicea")]
    public async Task<IActionResult> CallServiceA(string action, string payload)
    {
        var message = new ServiceMessage
        {
            Service = "ServiceA",
            Action = action,
            Payload = payload
        };

        await _producer.ProduceAsync("serviceA.requests", message);
        return Ok($"Request sent to ServiceA with action {action}");
    }
}
