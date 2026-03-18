using Microsoft.EntityFrameworkCore;
using AnomalyDetector.Db.Models;
using MongoDB.EntityFrameworkCore.Extensions;

namespace AnomalyDetector.Db;

public class MongoDbContext : DbContext
{
    public MongoDbContext(DbContextOptions<MongoDbContext> options) : base(options)
    {
    }

    public DbSet<ServerStatistics> ServerStatistics { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure ServerStatistics collection
        modelBuilder.Entity<ServerStatistics>()
            .ToCollection("serverStatistics");
    }
}
