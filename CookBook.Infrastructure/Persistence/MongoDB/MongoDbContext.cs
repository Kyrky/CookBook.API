using MongoDB.Driver;
using Microsoft.Extensions.Options;
using CookBook.Domain.Entities;

namespace CookBook.Infrastructure.Persistence.MongoDB;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        _database = client.GetDatabase(settings.Value.DatabaseName);
    }

    public IMongoCollection<Recipe> Recipes => _database.GetCollection<Recipe>("recipes");
    public IMongoCollection<MealPlan> MealPlans => _database.GetCollection<MealPlan>("meal_plans");
}