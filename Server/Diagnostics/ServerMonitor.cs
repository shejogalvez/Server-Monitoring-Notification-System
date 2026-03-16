using System.Diagnostics;
using System.Runtime.Versioning;

namespace server.diagnostics;

public class ServerMonitor : IServerMonitor
{
    public int SamplingIntervalSeconds { get; set; } = 5;

    [SupportedOSPlatform("windows")]
    public async Task StartMonitoringAsync(Action<ServerStatistics> onSample)
    {
        var process = Process.GetCurrentProcess();
        var processorCount = Environment.ProcessorCount;

        TimeSpan prevCpuTime = process.TotalProcessorTime;
        var prevTime = Stopwatch.GetTimestamp();

        while (true)
        {
            await Task.Delay(TimeSpan.FromSeconds(SamplingIntervalSeconds));

            process.Refresh();

            // CPU calculation
            var currentCpuTime = process.TotalProcessorTime;
            var currentTime = Stopwatch.GetTimestamp();

            double elapsedTime = (currentTime - prevTime) / (double)Stopwatch.Frequency;
            double cpuUsedMs = (currentCpuTime - prevCpuTime).TotalMilliseconds;

            double cpuPercent = cpuUsedMs / (elapsedTime * 1000 * processorCount) * 100;

            prevCpuTime = currentCpuTime;
            prevTime = currentTime;

            // Memory usage
            double memoryUsedMB = process.WorkingSet64 / 1024.0 / 1024.0;

            // Create a PerformanceCounter for available memory
            PerformanceCounter availableMemory = new("Memory", "Available MBytes");
            float availableMB = availableMemory.NextValue();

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