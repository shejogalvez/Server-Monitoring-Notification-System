
using System.Runtime.InteropServices;
using Server;
using Server.Diagnostics;
using Server.Queue;

// for the time being this is only used to read the appsettings file
var builder = WebApplication.CreateBuilder(args);

if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
{
    builder.Services.AddSingleton<IServerMonitor, WindowsServerMonitor>();
}
else
{
    builder.Services.AddSingleton<IServerMonitor, ServerMonitor>();
}
builder.Services.AddSingleton<IQueueProducer, Producer>();
builder.Services.AddHostedService<ServerMonitorWorker>();

var app = builder.Build();

app.Run();