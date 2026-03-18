using AnomalyDetector.Queue;
using AnomalyDetector.Signal;
using AnomalyDetector.Db.Repository;
using AnomalyDetector;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<IReceiver, Receiver>();
builder.Services.AddSingleton<DetectorService>();
builder.Services.AddSingleton<IRepositoryFactory, RepositoryFactory>();
builder.Services.AddHostedService<AnomalyDetectorWorker>();

var app = builder.Build();

app.Run();