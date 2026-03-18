namespace AnomalyDetector.Queue;

public interface IReceiver
{
    Action<MessageReceivedEventArgs>? OnMessageReceivedAction { get; set; }

    void Dispose();
    Task Listen(CancellationToken token = default);
}