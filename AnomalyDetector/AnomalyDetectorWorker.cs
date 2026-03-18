using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using AnomalyDetector.Db;
using AnomalyDetector.Db.Models;
using AnomalyDetector.Db.Repository;
using AnomalyDetector.Queue;
using AnomalyDetector.Signal;

namespace AnomalyDetector;

public class AnomalyDetectorWorker(
    ILogger<AnomalyDetectorWorker> logger,
    IReceiver receiver,
    IRepositoryFactory repositoryFactory,
    DetectorService anomalyDetectionService
    ) : BackgroundService
{

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        receiver.OnMessageReceivedAction = async (ea) =>
        {
            var repository = repositoryFactory.GetServerStatisticsRepository();

            var message = ea.Message;
            ServerStatistics stats = JsonSerializer.Deserialize<ServerStatistics>(message)!;
            var routingKey = ea.RoutingKey;
            stats.ServerIdentifier = routingKey.Split('.').Last();

            logger.LogInformation(" [x] Received {routingKey}:{message}", routingKey, message);
            await repository.AddAsync(stats);
            anomalyDetectionService.ProcessServerStatisticsData(stats);
        };
        await receiver.Listen(stoppingToken);
    }
}