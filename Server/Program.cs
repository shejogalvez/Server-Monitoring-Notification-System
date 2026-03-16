
using System.Runtime.InteropServices;
using server.diagnostics;
using Server.Queue;

if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
{
    throw new Exception("Unsupported OS");
}

var builder = WebApplication.CreateBuilder(args);

IQueueProducer producer = new Producer() 
{
    ServerIdentifier = builder.Configuration.GetValue<string>("ServerStatisticsConfig:ServerIdentifier") ?? ""
};

ServerMonitor monitor = new()
{
    SamplingIntervalSeconds = builder.Configuration.GetValue<int>("ServerStatisticsConfig:SamplingIntervalSeconds")
};
await monitor.StartMonitoringAsync(async stats =>
{
    await producer.SendStatistics(stats);
});
