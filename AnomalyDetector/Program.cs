using AnomalyDetector.Queue;
using AnomalyDetector.Signal;
using AnomalyDetector.Db.Repository;
using AnomalyDetector;
using AnomalyDetector.Db;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IReceiver, Receiver>();
builder.Services.AddSingleton<DetectorService>();
builder.Services.AddHostedService<AnomalyDetectorWorker>();

builder.Services.AddDbContext<MongoDbContext>();
builder.Services.AddScoped<ServerStatisticsRepository>();

builder.Services.AddSignalR();

var app = builder.Build();

app.MapGet("/statistics", async ([FromServices] ServerStatisticsRepository repository) =>
{
    return await repository.GetAllAsync();
});

string signalRUrl = builder.Configuration.GetValue<string>("SignalRConfig:SignalRUrl") ?? "/";
app.MapHub<AlertSystemHub>(signalRUrl);

app.Run();