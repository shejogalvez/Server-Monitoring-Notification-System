namespace Client;

public class ClientWorker(
    SignalRAlertClient alertClient
    ) : BackgroundService
{

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await alertClient.StartListening(retryCount: 3, stoppingToken);
    }
}