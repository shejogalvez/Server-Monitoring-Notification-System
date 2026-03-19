using System.Diagnostics;
using System.Runtime.Versioning;
namespace Server.Diagnostics;

[SupportedOSPlatform("windows")]
public class WindowsServerMonitor(IConfiguration configuration) : IServerMonitor
{
    public int SamplingIntervalSeconds { get; set; } = configuration.GetValue<int>("ServerStatisticsConfig:SamplingIntervalSeconds");

    static readonly string processName = Process.GetCurrentProcess().ProcessName;
    private readonly PerformanceCounter cpuCounter = new ("Process", "% Processor Time", processName);
    private readonly PerformanceCounter usedMemory = new ("Process", "Private Bytes", processName);
    private readonly PerformanceCounter availableMemory = new ("Memory", "Available MBytes");

    public async Task StartMonitoringAsync(Action<ServerStatistics> onSample, CancellationToken token)
    {
        cpuCounter.NextValue();
        while (true)
        {
            await Task.Delay(TimeSpan.FromSeconds(SamplingIntervalSeconds), token);
            
            if (token.IsCancellationRequested) return;

            // CPU usage
            double cpuPercent = cpuCounter.NextValue() / 100;

            // Memory usage
            double memoryUsedMB = usedMemory.NextValue() / 1024.0 / 1024.0;

            // Create a PerformanceCounter for available memory
            double availableMB = availableMemory.NextValue();

            var stats = new ServerStatistics
            {
                Timestamp = DateTime.UtcNow,
                CpuUsage = cpuPercent,
                MemoryUsage = memoryUsedMB,
                AvailableMemory = availableMB
            };

            onSample?.Invoke(stats);
        }
    }
}