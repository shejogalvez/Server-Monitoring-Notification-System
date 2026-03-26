using RabbitMQ.Client;
using Server.Diagnostics;
using System.Text;
using System.Text.Json;

namespace Server.Queue;

public sealed class Producer : IQueueProducer, IDisposable
{
    public string ServerIdentifier { get; set; }
    private IConnection Connection { get; init; }
    private IChannel Channel { get; set; }
    private readonly ConnectionFactory Factory;
    const string exchangeName = "ServerStatistics";
    const string queueName = "Statistics";
    public Producer(IConfiguration configuration)
    {
        ServerIdentifier = configuration.GetValue<string>("ServerStatisticsConfig:ServerIdentifier") ?? "";
        Factory = new ConnectionFactory { HostName = configuration.GetValue<string>("RabbitMQ:HostName") ?? "localhost", Port = configuration.GetValue<int>("RabbitMQ:Port", 5672) };
        Connection = Factory.CreateConnectionAsync().GetAwaiter().GetResult();
        Channel = Connection.CreateChannelAsync().GetAwaiter().GetResult();
        Channel.ExchangeDeclareAsync(exchange: exchangeName, type: ExchangeType.Topic);
        Channel.QueueDeclareAsync(queue: queueName, durable: false, exclusive: false, autoDelete: false,
            arguments: null);
    }


    public async Task SendStatistics(ServerStatistics stats)
    {
        var message = JsonSerializer.Serialize(stats);
        var body = Encoding.UTF8.GetBytes(message);
        var routingKey = $"ServerStatistics.{ServerIdentifier}";

        await Channel.BasicPublishAsync(exchange: exchangeName, routingKey: routingKey, body: body);
    }

    public void Dispose()
    {
        Connection.Dispose();
        Channel.Dispose();
    }
}
