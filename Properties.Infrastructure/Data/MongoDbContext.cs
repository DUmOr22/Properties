using Microsoft.Extensions.Options;
using Properties.Infrastructure.Data.Configurations;
using Properties.Domain.Entities;
using MongoDB.Driver;

namespace Properties.Infrastructure.Data
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;
        private static bool _isConfigured = false;
        private static readonly object _lock = new object();

        public MongoDbContext(IOptions<MongoDbSettings> settings)
        {
            if (!_isConfigured)
            {
                lock (_lock)
                {
                    if (!_isConfigured)
                    {
                        MongoDbConfiguration.Configure();
                        _isConfigured = true;
                    }
                }
            }

            // Configurar cliente con timeout
            var clientSettings = MongoClientSettings.FromConnectionString(settings.Value.ConnectionString);
            clientSettings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
            clientSettings.ConnectTimeout = TimeSpan.FromSeconds(5);
            clientSettings.SocketTimeout = TimeSpan.FromSeconds(5);

            var client = new MongoClient(clientSettings);
            _database = client.GetDatabase(settings.Value.DatabaseName);

            // Test connection
            try
            {
                _database.RunCommand<MongoDB.Bson.BsonDocument>(new MongoDB.Bson.BsonDocument("ping", 1));
                Console.WriteLine($"MongoDB connection successful to database: {settings.Value.DatabaseName}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MongoDB connection failed: {ex.Message}");
                throw;
            }
        }

        public IMongoCollection<Owner> Owners => _database.GetCollection<Owner>("Owners");
        public IMongoCollection<Property> Properties => _database.GetCollection<Property>("Properties");
        public IMongoCollection<PropertyImage> PropertyImages => _database.GetCollection<PropertyImage>("PropertyImages");
        public IMongoCollection<PropertyTrace> PropertyTraces => _database.GetCollection<PropertyTrace>("PropertyTrace");
    }
}