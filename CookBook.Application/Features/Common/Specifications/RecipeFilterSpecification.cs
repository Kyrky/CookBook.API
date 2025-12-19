using MongoDB.Driver;
using CookBook.Domain.Entities;

namespace CookBook.Application.Features.Common.Specifications;

public class RecipeFilterSpecification
{
    public FilterDefinition<Recipe>? Filter { get; private set; }

    public RecipeFilterSpecification()
    {
        Filter = Builders<Recipe>.Filter.Empty;
    }

    public RecipeFilterSpecification ByCategory(string category)
    {
        if (!string.IsNullOrWhiteSpace(category))
        {
            Filter &= Builders<Recipe>.Filter.Eq(r => r.Category, category);
        }
        return this;
    }

    public RecipeFilterSpecification ByCuisine(string cuisine)
    {
        if (!string.IsNullOrWhiteSpace(cuisine))
        {
            Filter &= Builders<Recipe>.Filter.Eq(r => r.Cuisine, cuisine);
        }
        return this;
    }

    public RecipeFilterSpecification BySearchTerm(string searchTerm)
    {
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var searchFilter = Builders<Recipe>.Filter.Or(
                Builders<Recipe>.Filter.Regex(r => r.Name, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                Builders<Recipe>.Filter.Regex(r => r.Description, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                Builders<Recipe>.Filter.Regex(r => r.Category, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i")),
                Builders<Recipe>.Filter.Regex(r => r.Cuisine, new MongoDB.Bson.BsonRegularExpression(searchTerm, "i"))
            );
            Filter &= searchFilter;
        }
        return this;
    }

    public RecipeFilterSpecification WithMaxPrepTime(int maxPrepTime)
    {
        Filter &= Builders<Recipe>.Filter.Lte(r => r.PrepTimeMinutes, maxPrepTime);
        return this;
    }

    public RecipeFilterSpecification WithMaxCookTime(int maxCookTime)
    {
        Filter &= Builders<Recipe>.Filter.Lte(r => r.CookTimeMinutes, maxCookTime);
        return this;
    }
}