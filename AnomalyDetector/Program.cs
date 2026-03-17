using System.Text;
using AnomalyDetector.Queue;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var receiver = new Receiver()
{
    OnMessageReceivedAction = (ea) =>
    {
        var body = ea.Body.ToArray();
        var message = Encoding.UTF8.GetString(body);
        var routingKey = ea.RoutingKey;

        Console.WriteLine($" [x] Received {routingKey}:{message}");
    }
};

Console.WriteLine("listening for messages...");
await receiver.Listen();

Console.WriteLine(" Press [enter] to exit.");
Console.ReadLine();