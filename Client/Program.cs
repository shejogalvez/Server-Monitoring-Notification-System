using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Configuration;

using Common.Model;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();

// start connection
string? signalRUrl = configuration.GetValue<string>("SignalRConfig:SignalRUrl");
ArgumentException.ThrowIfNullOrWhiteSpace(signalRUrl);

var connection = new HubConnectionBuilder()
    .WithUrl(signalRUrl)
    .WithAutomaticReconnect()
    .Build();

connection.On<AlertType, ServerStatistics>("ReceiveAlert", (type, stats) =>
{
    Console.WriteLine($"""
    Received alert(s): {type}, with ServerStatistics:
    [{stats.Timestamp:HH:mm:ss}] Published from {stats.ServerIdentifier} —
    CPU: {stats.CpuUsage*100}% | Memory: {stats.MemoryUsage} MB | Available Memory: {stats.AvailableMemory} MB, 
    """);
});

connection.Reconnected += async (connId) => Console.WriteLine($"reconnected with Id: {connId}\nlistening for alerts");

connection.Reconnecting += async (error) => Console.WriteLine($"trying to reconnect, error {error?.Message}");

await connection.StartAsync();
Console.WriteLine("listening for alerts");

Console.WriteLine("Press enter to exit the program...");
Console.ReadLine();
