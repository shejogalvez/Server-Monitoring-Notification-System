namespace server.diagnostics;

public interface IServerMonitor
{
    int SamplingIntervalSeconds { get; set; }

    Task StartMonitoringAsync(Action<ServerStatistics> onSample);
}