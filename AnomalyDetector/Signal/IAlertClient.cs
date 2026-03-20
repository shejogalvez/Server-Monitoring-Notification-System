using Common.Model;

namespace AnomalyDetector.Signal
{
    public interface IAlertClient
    {
        Task ReceiveAlert(AlertType type, ServerStatistics stats);
    }
}