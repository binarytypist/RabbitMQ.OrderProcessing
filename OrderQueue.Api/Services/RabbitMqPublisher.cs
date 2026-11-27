
using System.Text;
using System.Text.Json;
using RabbitMQ.Client;
using OrderQueue.Api.Messages;

namespace OrderQueue.Api.Services;

public sealed class RabbitMqPublisher : IAsyncDisposable
{
    private readonly IConnection _connection;
    private readonly IChannel _channel;

    private const string QueueName = "orders-queue";

    public RabbitMqPublisher()
    {
        var factory = new ConnectionFactory
        {
            HostName = "localhost",
            Port = 5673,
            UserName = "admin",
            Password = "admin123"
        };

        _connection = factory.CreateConnectionAsync()
            .GetAwaiter().GetResult();

        _channel = _connection.CreateChannelAsync()
            .GetAwaiter().GetResult();

        _channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false
        ).GetAwaiter().GetResult();
    }

    public async Task PublishAsync(OrderCreated message)
    {
        var json = JsonSerializer.Serialize(message);

        var body = Encoding.UTF8.GetBytes(json);

        var properties = new BasicProperties
        {
            Persistent = true
        };

        await _channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: QueueName,
            mandatory: true,
            basicProperties: properties,
            body: body
        );
    }

    public async ValueTask DisposeAsync()
    {
        await _channel.DisposeAsync();
        await _connection.DisposeAsync();
    }
}

// http://localhost:5145/swagger/index.html 