using AnomalyDetector.Db.Models;

namespace AnomalyDetector.Signal
{
    [Flags]
    public enum AlertType
    {
        None =                  0b0000,
        HighCpuUsage =          0b0001,
        HighMemoryUsage =       0b0010,
        AnomalyCpuUsage =       0b0100,
        AnomalyMemoryUsage =    0b1000,
    }

    public interface IAlertClient
    {
        Task ReceiveAlert(AlertType type, ServerStatistics stats);
    }
}