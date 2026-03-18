namespace Server.Diagnostics;

public interface IServerMonitor
{
    int SamplingIntervalSeconds { get; set; }

    Task StartMonitoringAsync(Action<ServerStatistics> onSample, CancellationToken token);
}