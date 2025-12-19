using MongoDB.Driver;
using Microsoft.Extensions.Options;
using CookBook.Domain.Entities;

namespace CookBook.Infrastructure.Persistence.MongoDB;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;
    public IMongoClient Client { get; private set; }
    public IMongoDatabase Database => _database;

    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        Client = client;
        _database = client.GetDatabase(settings.Value.DatabaseName);
    }

    public IMongoCollection<Recipe> Recipes => _database.GetCollection<Recipe>("recipes");
    public IMongoCollection<MealPlan> MealPlans => _database.GetCollection<MealPlan>("meal_plans");
    public IMongoCollection<User> Users => _database.GetCollection<User>("users");
    public IMongoCollection<Comment> Comments => _database.GetCollection<Comment>("comments");
    public IMongoCollection<Collection> Collections => _database.GetCollection<Collection>("collections");

}