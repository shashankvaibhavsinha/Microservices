using Confluent.Kafka;
using System.Text.Json;
using Shared.Models;

namespace Shared.Messaging;

public class KafkaProducer
{
    private readonly IProducer<string, string> _producer;

    public KafkaProducer(string bootstrapServers)
    {
        var config = new ProducerConfig { BootstrapServers = bootstrapServers };
        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task ProduceAsync(string topic, ServiceMessage message)
    {
        var value = JsonSerializer.Serialize(message);
        await _producer.ProduceAsync(topic, new Message<string, string>
        {
            Key = message.CorrelationId,
            Value = value
        });
    }
}
