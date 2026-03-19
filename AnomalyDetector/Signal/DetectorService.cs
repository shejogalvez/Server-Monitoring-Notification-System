using System.Diagnostics.Tracing;
using AnomalyDetector.Db.Models;
using Microsoft.AspNetCore.SignalR;

namespace AnomalyDetector.Signal;

public class DetectorService(IConfiguration configuration, IHubContext<AlertSystemHub> hubContext)
{
    private double MemoryAnomalyThreshold { get; } = 
    configuration.GetValue<double>("AnomalyDetectionConfig:MemoryUsageAnomalyThresholdPercentage");
    private double CpuAnomalyThreshold { get; } = 
    configuration.GetValue<double>("AnomalyDetectionConfig:CpuUsageAnomalyThresholdPercentage");
    private double MemoryUsageThreshold { get; } = 
    configuration.GetValue<double>("AnomalyDetectionConfig:MemoryUsageThresholdPercentage");
    private double CpuUsageThreshold { get; } = 
    configuration.GetValue<double>("AnomalyDetectionConfig:CpuUsageThresholdPercentage");

    private double LastCpuUsageRecorded { get; set; } = 1;
    private double LastMemoryUsageRecorded { get; set; } = 1;
    
    public async void ProcessServerStatisticsData(ServerStatistics data)
    {
        AlertType type = AlertType.None;
        if (data.CpuUsage > CpuUsageThreshold) 
        {
            // Send High cpu usage alert in SignalR
            type |= AlertType.HighCpuUsage;
        }
        double memoryUsagePercentage = data.MemoryUsage / (data.AvailableMemory + data.MemoryUsage);
        if (memoryUsagePercentage > MemoryUsageThreshold)
        {
            // Send high memory usage alert
            type |= AlertType.HighMemoryUsage;
        }
        if (data.CpuUsage > LastCpuUsageRecorded * (1 + CpuAnomalyThreshold))
        {
            // Send anomaly cpu usage alert 
            type |= AlertType.AnomalyCpuUsage;
        }
        if (data.MemoryUsage > LastMemoryUsageRecorded * (1 + MemoryAnomalyThreshold))
        {
            // Send anomaly memory usage alert 
            type |= AlertType.AnomalyMemoryUsage;
        }
        if (type != AlertType.None)
        {
            await hubContext.Clients.All.SendAsync(nameof(IAlertClient.ReceiveAlert), type, data);
        }

        LastCpuUsageRecorded = data.CpuUsage;
        LastMemoryUsageRecorded = data.MemoryUsage;
    }

    
}