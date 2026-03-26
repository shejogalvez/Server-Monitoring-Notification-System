using System.Diagnostics;

namespace Server.Diagnostics;

public class ServerMonitor(IConfiguration configuration) : IServerMonitor
{
    public int SamplingIntervalSeconds { get; set; } = configuration.GetValue<int>("ServerStatisticsConfig:SamplingIntervalSeconds");

    public async Task StartMonitoringAsync(Action<ServerStatistics> onSample, CancellationToken token)
    {
        var process = Process.GetCurrentProcess();
        var processorCount = Environment.ProcessorCount;

        TimeSpan prevCpuTime = process.TotalProcessorTime;
        var prevTime = Stopwatch.GetTimestamp();

        while (true)
        {
            await Task.Delay(TimeSpan.FromSeconds(SamplingIntervalSeconds), token);

            if (token.IsCancellationRequested) return;

            process.Refresh();

            // CPU calculation
            var currentCpuTime = process.TotalProcessorTime;
            var currentTime = Stopwatch.GetTimestamp();

            double elapsedTime = (currentTime - prevTime) / (double)Stopwatch.Frequency;
            double cpuUsedMs = (currentCpuTime - prevCpuTime).TotalMilliseconds;

            double cpuPercent = cpuUsedMs / (elapsedTime * 1000 * processorCount);

            prevCpuTime = currentCpuTime;
            prevTime = currentTime;

            // Memory usage
            double memoryUsedMB = process.PrivateMemorySize64 / 1024.0 / 1024.0;

            // Use specific OS command to obtain free memory
            var memoryMetrics = MemoryMetricsClient.GetMetrics();
            double availableMB = memoryMetrics.Free;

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