
namespace Common.Model;

public class ServerStatistics
{
    public string? Id { get; set; }

    public string ServerIdentifier { get; set; } = string.Empty;
    
    public double MemoryUsage { get; set; } // in MB

    public double AvailableMemory { get; set; } // in MB
    
    public double CpuUsage { get; set; } // percentage

    public DateTime Timestamp { get; set; }
}
