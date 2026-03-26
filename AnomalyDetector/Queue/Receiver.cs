using Microsoft.Net.Http.Headers;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace AnomalyDetector.Queue;

// Recieves messages from RabbitMQ and executes a configurable action
public class Receiver : IReceiver
{

    private IConnection Connection { get; init; }
    private IChannel Channel { get; set; }
    private readonly ConnectionFactory Factory;
    public Action<MessageReceivedEventArgs>? OnMessageReceivedAction { get; set; }
    const string exchangeName = "ServerStatistics";
    const string queueName = "Statistics";
    public Receiver(IConfiguration configuration)
    {
        Factory = new ConnectionFactory { HostName = configuration.GetValue<string>("RabbitMQ:HostName") ?? "localhost", Port = configuration.GetValue<int>("RabbitMQ:Port", 5672) };
        Connection = Factory.CreateConnectionAsync().GetAwaiter().GetResult();
        Channel = Connection.CreateChannelAsync().GetAwaiter().GetResult();
        Channel.ExchangeDeclareAsync(exchange: exchangeName, type: ExchangeType.Topic);
        Channel.QueueDeclareAsync(queue: queueName, durable: false, exclusive: false, autoDelete: false,
            arguments: null);
    }


    public async Task Listen(CancellationToken token = default)
    {
        ArgumentNullException.ThrowIfNull(OnMessageReceivedAction);
        await Channel.QueueBindAsync(queue: queueName, exchange: exchangeName, routingKey: "ServerStatistics.*", cancellationToken: token);

        var consumer = new AsyncEventingBasicConsumer(Channel);
        consumer.ReceivedAsync += (model, ea) =>
        {
            var message = Encoding.UTF8.GetString(ea.Body.ToArray());
            var eventArgs = new MessageReceivedEventArgs(message, ea.RoutingKey);
            OnMessageReceivedAction(eventArgs);
            return Task.CompletedTask;
        };

        await Channel.BasicConsumeAsync("Statistics", autoAck: true, consumer: consumer, cancellationToken: token);
    }

    public void Dispose()
    {
        Connection.Dispose();
        Channel.Dispose();
    }
}
