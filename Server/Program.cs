
using server.diagnostics;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();

var cancellationToken = new CancellationToken();
ServerMonitor monitor = new()
{
    SamplingIntervalSeconds = 3
};
await monitor.StartMonitoringAsync(stats =>
{
    Console.WriteLine($"[{stats.Timestamp}] CPU: {stats.CpuUsage:F2}% | Memory: {stats.MemoryUsage:F2} MB | Available Memory: {stats.AvailableMemory:F2} MB");
});
