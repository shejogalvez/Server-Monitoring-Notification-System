using Common.Model;
using Microsoft.AspNetCore.SignalR.Client;

namespace Client;
public class SignalRAlertClient
{
    HubConnection HubConnection { get; set; }
    ILogger _logger { get; set; }

    public SignalRAlertClient(IConfiguration configuration, ILogger<SignalRAlertClient> logger)
    {
        _logger = logger;
        string? signalRUrl = configuration.GetValue<string>("SignalRConfig:SignalRUrl");
        ArgumentException.ThrowIfNullOrWhiteSpace(signalRUrl);
        HubConnection = new HubConnectionBuilder()
        .WithUrl(signalRUrl)
        .WithAutomaticReconnect()
        .Build();
        
        _logger.LogInformation("connected to url: {signalRUrl}", signalRUrl);

        HubConnection.On<AlertType, ServerStatistics>("ReceiveAlert", OnAlert);
    }

    private void OnAlert(AlertType type, ServerStatistics stats)
    {
        _logger.LogInformation($"""
        Received alert(s): {type}, with ServerStatistics:
        [{stats.Timestamp:HH:mm:ss}] Published from {stats.ServerIdentifier} —
        CPU: {stats.CpuUsage * 100}% | Memory: {stats.MemoryUsage} MB | Available Memory: {stats.AvailableMemory} MB, 
        """);
    }

    public async Task StartListening(int retryCount = 0, CancellationToken token = default)
    {
        int count = 0;
        Random random = new ();
        while (count <= retryCount)
        {
            try
            {
                await HubConnection.StartAsync(token);
                break;
            }
            catch(Exception e)
            {
                _logger.LogWarning("retry failed {count} with error {Message}", count, e.Message);
                await Task.Delay(random.Next() % 10000 + 5000, token); // wait between 5 and 15 seconds
                count++;
            }
        }
        if (count <= retryCount)
        {
            _logger.LogInformation("client is listening for alerts...");
        }
    }
}