namespace AnomalyDetector.Db.Repository;

public interface IRepositoryFactory
{
    ServerStatisticsRepository GetServerStatisticsRepository();
}

public class RepositoryFactory : IRepositoryFactory
{
    public ServerStatisticsRepository GetServerStatisticsRepository() => new(new MongoDbContext());
}