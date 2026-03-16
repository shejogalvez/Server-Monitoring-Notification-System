
using System.Runtime.InteropServices;
using server.diagnostics;

if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
{
    throw new Exception("Unsupported OS");
}

var builder = WebApplication.CreateBuilder(args);

ServerMonitor monitor = new()
{
    SamplingIntervalSeconds = builder.Configuration.GetValue<int>("ServerStatisticsConfig:SamplingIntervalSeconds")
};
await monitor.StartMonitoringAsync(stats =>
{
    Console.WriteLine($"[{stats.Timestamp}] CPU: {stats.CpuUsage:F2}% | Memory: {stats.MemoryUsage:F2} MB | Available Memory: {stats.AvailableMemory:F2} MB");
});
