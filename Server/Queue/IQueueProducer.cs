using Server.Diagnostics;

namespace Server.Queue;

public interface IQueueProducer
{
    string ServerIdentifier { get; set; }

    Task SendStatistics(ServerStatistics stats);
}