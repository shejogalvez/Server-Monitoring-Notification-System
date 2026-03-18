using AnomalyDetector.Db.Models;

namespace AnomalyDetector.Signal;

public class DetectorService(IConfiguration configuration)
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
    private double LastMemoryUsageRecorder { get; set; } = 1;
    
    public async void ProcessServerStatisticsData(ServerStatistics data)
    {
        if (data.CpuUsage > CpuUsageThreshold) 
        {
            // Send High cpu usage alert in SignalR
        }
        double memoryUsagePercentage = data.MemoryUsage / data.AvailableMemory;
        if (memoryUsagePercentage > MemoryUsageThreshold)
        {
            // Send high memory usage alert
        }
        if (data.CpuUsage - LastCpuUsageRecorded > CpuAnomalyThreshold)
        {
            // Send anomaly cpu usage alert 
        }
        if (memoryUsagePercentage - LastMemoryUsageRecorder > MemoryAnomalyThreshold)
        {
            // Send anomaly memory usage alert 
        }
    }

    
}