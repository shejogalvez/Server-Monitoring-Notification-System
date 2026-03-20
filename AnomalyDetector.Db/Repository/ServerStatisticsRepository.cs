using Common.Model;
using Microsoft.EntityFrameworkCore;

namespace AnomalyDetector.Db.Repository;

public class ServerStatisticsRepository
{
    private readonly MongoDbContext _context;

    public ServerStatisticsRepository(MongoDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Adds a new server statistics record to the database.
    /// </summary>
    public async Task<ServerStatistics> AddAsync(ServerStatistics statistics)
    {
        await _context.ServerStatistics.AddAsync(statistics);
        await _context.SaveChangesAsync();
        return statistics;
    }

    /// <summary>
    /// Retrieves a server statistics record by ID.
    /// </summary>
    public async Task<ServerStatistics?> GetByIdAsync(string id)
    {
        return await _context.ServerStatistics.FirstOrDefaultAsync(s => s.Id == id);
    }

    /// <summary>
    /// Retrieves all statistics for a specific server.
    /// </summary>
    public async Task<List<ServerStatistics>> GetByServerIdentifierAsync(string serverIdentifier)
    {
        return await _context.ServerStatistics
            .Where(s => s.ServerIdentifier == serverIdentifier)
            .OrderByDescending(s => s.Timestamp)
            .ToListAsync();
    }

    /// <summary>
    /// Retrieves all server statistics records.
    /// </summary>
    public async Task<List<ServerStatistics>> GetAllAsync()
    {
        return await _context.ServerStatistics
            .OrderByDescending(s => s.Timestamp)
            .ToListAsync();
    }

    /// <summary>
    /// Updates an existing server statistics record.
    /// </summary>
    public async Task<ServerStatistics> UpdateAsync(ServerStatistics statistics)
    {
        _context.ServerStatistics.Update(statistics);
        await _context.SaveChangesAsync();
        return statistics;
    }

    /// <summary>
    /// Deletes a server statistics record by ID.
    /// </summary>
    public async Task<bool> DeleteAsync(string id)
    {
        var statistics = await GetByIdAsync(id);
        if (statistics == null)
            return false;

        _context.ServerStatistics.Remove(statistics);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteByServerIdentifierAsync(string serverIdentifier)
    {
        var statistics = await GetByServerIdentifierAsync(serverIdentifier);
        if (statistics.Count == 0)
            return false;

        foreach (var stat in statistics)
        {
            _context.ServerStatistics.Remove(stat);
        }
        await _context.SaveChangesAsync();
        return true;
    }

}
