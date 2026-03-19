using Server.Diagnostics;
using Server.Queue;

namespace Server;

public class ServerMonitorWorker (
    ILogger<ServerMonitorWorker> logger,
    IQueueProducer producer,
    IServerMonitor monitor
    ) : BackgroundService
{

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await monitor.StartMonitoringAsync(async stats =>
        {
            logger.LogInformation($"[{stats.Timestamp}] CPU: {stats.CpuUsage*100:F2}% | Memory: {stats.MemoryUsage:F2} MB | Available Memory: {stats.AvailableMemory:F2} MB");
            await producer.SendStatistics(stats);
        }, stoppingToken);
    }
}