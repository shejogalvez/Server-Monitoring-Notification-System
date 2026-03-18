
using System.Runtime.InteropServices;
using Server.Diagnostics;
using Server.Queue;

// for the time being this is only used to read the appsettings file
var builder = WebApplication.CreateBuilder(args);

IServerMonitor monitor;
if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
{
    monitor = new WindowsServerMonitor(builder.Configuration);
}
else
{
    monitor = new ServerMonitor(builder.Configuration);
}

IQueueProducer producer = new Producer(builder.Configuration);

await monitor.StartMonitoringAsync(async stats =>
{
    Console.WriteLine($"[{stats.Timestamp}] CPU: {stats.CpuUsage:F2}% | Memory: {stats.MemoryUsage:F2} MB | Available Memory: {stats.AvailableMemory:F2} MB");
    await producer.SendStatistics(stats);
});
