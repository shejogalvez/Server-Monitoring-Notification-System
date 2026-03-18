namespace Server.Diagnostics;

// Define a class for server statistics
public record class ServerStatistics
{
    public double MemoryUsage { get; set; } // in MB
    public double AvailableMemory { get; set; } // in MB
    public double CpuUsage { get; set; } // percentage
    public DateTime Timestamp { get; set; }
}