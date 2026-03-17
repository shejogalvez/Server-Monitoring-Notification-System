using Microsoft.Net.Http.Headers;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace AnomalyDetector.Queue;

// Recieves messages from RabbitMQ and executes a configurable action
public class Receiver
{
    
    private IConnection Connection { get; init; } = Factory.CreateConnectionAsync().GetAwaiter().GetResult();
    private IChannel Channel { get; set; }
    private static readonly ConnectionFactory Factory = new () { HostName = "localhost" };
    public Action<BasicDeliverEventArgs>? OnMessageReceivedAction { get; set; }
    const string exchangeName = "ServerStatistics";
    const string queueName = "Statistics";
    public Receiver()
    {
        Channel = Connection.CreateChannelAsync().GetAwaiter().GetResult();
        Channel.ExchangeDeclareAsync(exchange: exchangeName, type: ExchangeType.Topic);
        Channel.QueueDeclareAsync(queue: queueName, durable: false, exclusive: false, autoDelete: false,
            arguments: null);
    }


    public async Task Listen()
    {
        ArgumentNullException.ThrowIfNull(OnMessageReceivedAction);
        await Channel.QueueBindAsync(queue: queueName, exchange: exchangeName, routingKey: "ServerStatistics.*");

        var consumer = new AsyncEventingBasicConsumer(Channel);
        consumer.ReceivedAsync += (model, ea) =>
        {
            OnMessageReceivedAction(ea);
            return Task.CompletedTask;
        };

        await Channel.BasicConsumeAsync("Statistics", autoAck: true, consumer: consumer);
    }

    public void Dispose()
    {
        Connection.Dispose();
        Channel.Dispose();
    }
}
