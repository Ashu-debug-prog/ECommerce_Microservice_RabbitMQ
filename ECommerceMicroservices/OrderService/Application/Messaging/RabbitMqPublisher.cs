using RabbitMQ.Client;
using System.Text;
using System.Text.Json;
using OrderService.Application.Interfaces;

namespace OrderService.Infrastructure.Messaging;

public class RabbitMqPublisher : IMessagePublisher// implements IMessagePublisher and reponsible for publishing events to rabbitmq
{
    private readonly IConnection _connection;//opens tcp connection
    private readonly IChannel _channel;

    public RabbitMqPublisher()//constructor
    {
        var factory = new ConnectionFactory()// This contains configuration needed to connect to RabbitMQ
        {
            HostName = "localhost"//conncets to local host
        };

        // Create connection (async forced sync)
        _connection = factory.CreateConnectionAsync()
                             .GetAwaiter()
                             .GetResult();

        // Create channel
        _channel = _connection.CreateChannelAsync()
                              .GetAwaiter()
                              .GetResult();

        // Declare queue
        _channel.QueueDeclareAsync(
            queue: "order-created",
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null)
            .GetAwaiter()
            .GetResult();
    }

    public void Publish<T>(T message)
    {
        var json = JsonSerializer.Serialize(message);
        var body = Encoding.UTF8.GetBytes(json);

        var properties = new BasicProperties
        {
            // Mark message as persistent
            // So it survives broker restart (if queue is durable)
            Persistent = true
        };

        _channel.BasicPublishAsync<BasicProperties>(//This sends the message to RabbitMQ.
            exchange: "",//default exchange if routingKey = "order-created RabbitMQ delivers message directly to queue name orderd -created
            routingKey: "order-created",//must match the queue name
            mandatory: false,//false so no queue found message will drop if true message will return
            basicProperties: properties,
            body: body)//actual message content
            .GetAwaiter()
            .GetResult();
    }
}