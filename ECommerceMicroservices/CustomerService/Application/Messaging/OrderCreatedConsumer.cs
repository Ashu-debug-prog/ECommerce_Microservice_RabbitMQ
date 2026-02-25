    using RabbitMQ.Client;
    using RabbitMQ.Client.Events;
    using System.Text;
    using System.Text.Json;
    using CustomerService.Application.Events;

    namespace CustomerService.Infrastructure.Messaging;

    public class OrderCreatedConsumer : BackgroundService
    {
        private IConnection _connection;
        private IChannel _channel;

        //This method comes from:BackgroundService class"ExecuteAsync"
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)//Cancelation token is used to stop the background services if we restart or stop the service
        {
            var factory = new ConnectionFactory()//connectionfactory is class from rabitmq It is used to create a connection to RabbitMQ Server.(holds the setup of connection)
            {
                HostName = "localhost"//Connect to RabbitMQ running on your local machine..
            };


            _connection = await factory.CreateConnectionAsync();//Opens a TCP connection, Between your microservice and RabbitMQ Server, On default port 5672
            _channel = await _connection.CreateChannelAsync();//channel is lightweight single virtual connection inside virtual connection

            await _channel.QueueDeclareAsync(
                queue: "order-created",//name of the queue
                durable: true,//Even if RabbitMQ restarts, the queue will still exist if false queue disappears.
                exclusive: false,//This controls who can use the queue 1 microservice or multiple microservices
                autoDelete: false,//This controls auto removal Queues stays if false and if true it gets deleted as soon as customer disconnects.
                arguments: null);//This is for advanced settings like:max queue size,Message expiry time, prirority queue.

            var consumer = new AsyncEventingBasicConsumer(_channel);//creating a consumer object that will listen to messages from a queue in RabbitMQ.

            consumer.ReceivedAsync += async (sender, ea) =>//function executes when message arrives
            {
                var body = ea.Body.ToArray();//converting message into byte format
                var json = Encoding.UTF8.GetString(body);//converts byte to string

                var orderEvent = JsonSerializer.Deserialize<OrderCreatedEvent>(json);//This converts JSON into your C# object

                Console.WriteLine($"🔥 Order Received in CustomerService:");
                Console.WriteLine($"OrderId: {orderEvent?.OrderId}");
                Console.WriteLine($"CustomerId: {orderEvent?.CustomerId}");
                Console.WriteLine($"TotalAmount: {orderEvent?.TotalAmount}");

                await _channel.BasicAckAsync(ea.DeliveryTag, false);//confirmation sent from consumer to RabbitMQ(after succesfully processing this message)
            };

            await _channel.BasicConsumeAsync(
                queue: "order-created",
                autoAck: false,
                consumer: consumer);
        }
    }