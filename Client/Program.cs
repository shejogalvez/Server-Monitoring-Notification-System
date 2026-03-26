using Client;

var builder = WebApplication.CreateBuilder();

builder.Services.AddSingleton<SignalRAlertClient>();
builder.Services.AddHostedService<ClientWorker>();

var app = builder.Build();

app.Run();