using RabbitMQ.Client;
using server.diagnostics;
using System.Text;
using System.Text.Json;

namespace Server.Queue;

public class Producer : IQueueProducer
{
    public required string ServerIdentifier { get; set; }

    public async Task SendStatistics(ServerStatistics stats)
    {
        var factory = new ConnectionFactory { HostName = "localhost" };
        using var connection = await factory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();

        await channel.ExchangeDeclareAsync(exchange: "ServerStatistics", type: ExchangeType.Topic);

        var message = JsonSerializer.Serialize(stats);
        var body = Encoding.UTF8.GetBytes(message);
        var routingKey = $"ServerStatistics.{ServerIdentifier}";

        await channel.BasicPublishAsync(exchange: "ServerStatistics", routingKey: routingKey, body: body);
    }
}
