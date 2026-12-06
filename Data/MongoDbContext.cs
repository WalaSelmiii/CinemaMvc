using CinemaMvc.Models;
using MongoDB.Driver;

namespace CinemaMvc.Data
{
    public class MongoDbContext
    {
        public IMongoCollection<Review> Reviews { get; }

        public MongoDbContext(IConfiguration configuration)
        {
            var connectionString =
                configuration["MongoDb:ConnectionString"];

            var databaseName =
                configuration["MongoDb:DatabaseName"];

            if (string.IsNullOrWhiteSpace(connectionString))
                throw new Exception("MongoDB connection string is missing.");

            var client = new MongoClient(connectionString);

            var database = client.GetDatabase(databaseName);

            Reviews = database.GetCollection<Review>("Reviews");
        }
    }
}