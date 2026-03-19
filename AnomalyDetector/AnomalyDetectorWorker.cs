using System.Text.Json;
using AnomalyDetector.Db.Models;
using AnomalyDetector.Db.Repository;
using AnomalyDetector.Queue;
using AnomalyDetector.Signal;

namespace AnomalyDetector;

public class AnomalyDetectorWorker(
    IReceiver receiver,
    DetectorService anomalyDetectionService,
    IServiceProvider serviceProvider
    ) : BackgroundService
{

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        receiver.OnMessageReceivedAction = async (ea) =>
        {
            var message = ea.Message;
            ServerStatistics stats = JsonSerializer.Deserialize<ServerStatistics>(message)!;
            var routingKey = ea.RoutingKey;
            stats.ServerIdentifier = routingKey.Split('.').Last();

            anomalyDetectionService.ProcessServerStatisticsData(stats);
            
            using (var scope = serviceProvider.CreateScope())
            {
                var repository = scope.ServiceProvider.GetRequiredService<ServerStatisticsRepository>();
                await repository.AddAsync(stats);
            } 
        };
        await receiver.Listen(stoppingToken);
    }
}