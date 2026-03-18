using Microsoft.EntityFrameworkCore;
using AnomalyDetector.Db.Models;
using MongoDB.EntityFrameworkCore.Extensions;

namespace AnomalyDetector.Db;

public class MongoDbContext : DbContext
{
    public MongoDbContext(): this(new DbContextOptions<MongoDbContext>())
    {
        Database.AutoTransactionBehavior = AutoTransactionBehavior.Never;
    }
    public MongoDbContext(DbContextOptions<MongoDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string ConnectionString = Environment.GetEnvironmentVariable("ConnectionString")!;
        string DatabaseName = Environment.GetEnvironmentVariable("DatabaseName")!;
        optionsBuilder.UseMongoDB(
            connectionString: ConnectionString, databaseName: DatabaseName
        );
    }

    public DbSet<ServerStatistics> ServerStatistics { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure ServerStatistics collection
        modelBuilder.Entity<ServerStatistics>()
            .ToCollection("serverStatistics");

        modelBuilder.Entity<ServerStatistics>()
            .Property(x => x.Id)
            .ValueGeneratedOnAdd();
    }
}
