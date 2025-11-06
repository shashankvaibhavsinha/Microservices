using Confluent.Kafka;
using System.Text.Json;
using Shared.Models;

namespace Shared.Messaging;

public class KafkaConsumer
{
    private readonly IConsumer<string, string> _consumer;

    public KafkaConsumer(string bootstrapServers, string groupId, string topic)
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = bootstrapServers,
            GroupId = groupId,
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        _consumer = new ConsumerBuilder<string, string>(config).Build();
        _consumer.Subscribe(topic);
    }

    public void Consume(Func<ServiceMessage, Task> onMessage, CancellationToken token)
    {
        Task.Run(async () =>
        {
            while (!token.IsCancellationRequested)
            {
                var cr = _consumer.Consume(token);
                var message = JsonSerializer.Deserialize<ServiceMessage>(cr.Message.Value);
                if (message != null)
                {
                    await onMessage(message);
                }
            }
        }, token);
    }
}
