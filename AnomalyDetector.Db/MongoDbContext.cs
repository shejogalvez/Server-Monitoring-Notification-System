using Microsoft.EntityFrameworkCore;
using MongoDB.EntityFrameworkCore.Extensions;
using MongoDB.Bson;

using Common.Model;

namespace AnomalyDetector.Db;

public class MongoDbContext : DbContext
{
    public MongoDbContext(DbContextOptions<MongoDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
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
            .ValueGeneratedOnAdd()
            .HasBsonRepresentation(BsonType.ObjectId);
        
        modelBuilder.Entity<ServerStatistics>()
            .HasKey(x => x.Id);
    }
}
