using Shared.Messaging;
using Shared.Models;
using Shared.Business;

namespace ServiceB.Consumers;

public class ServiceBConsumer : BackgroundService
{
    private readonly KafkaConsumer _consumer;
    private readonly KafkaProducer _producer;
    private readonly ActionHandlerFactory _factory;

    public ServiceBConsumer(KafkaConsumer consumer, KafkaProducer producer, ActionHandlerFactory factory)
    {
        _consumer = consumer;
        _producer = producer;
        _factory = factory;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _consumer.Consume(async (message) =>
        {
            try
            {
                var handler = _factory.Resolve(message.Action);
                var result = await handler.HandleAsync(message.Payload);

                var response = new ServiceMessage
                {
                    Service = "ServiceA",
                    Action = message.Action,
                    Payload = result,
                    CorrelationId = message.CorrelationId
                };

                await _producer.ProduceAsync("serviceA.responses", response);
                Console.WriteLine($"Processed {message.Action}, sent response");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }, stoppingToken);

        return Task.CompletedTask;
    }
}
