using AnomalyDetector.Queue;
using AnomalyDetector.Signal;
using AnomalyDetector.Db.Repository;
using AnomalyDetector;
using AnomalyDetector.Db;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IReceiver, Receiver>();
builder.Services.AddSingleton<DetectorService>();
builder.Services.AddHostedService<AnomalyDetectorWorker>();

builder.Services.AddDbContext<MongoDbContext>();
builder.Services.AddScoped<ServerStatisticsRepository>();

var app = builder.Build();

app.Run();