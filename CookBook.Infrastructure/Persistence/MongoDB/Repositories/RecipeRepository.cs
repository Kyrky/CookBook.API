using System.Linq.Expressions;
using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;
using MongoDB.Driver;

namespace CookBook.Infrastructure.Persistence.MongoDB.Repositories;

public class RecipeRepository : BaseRepository<Recipe>, IRecipeRepository
{
    public RecipeRepository(MongoDbContext context) : base(context, "Recipes")
    {
    }

    public async Task<IEnumerable<Recipe>> GetByCategoryAsync(string category)
    {
        return await FindAsync(r => r.Category == category);
    }

    public async Task<IEnumerable<Recipe>> GetByCuisineAsync(string cuisine)
    {
        return await FindAsync(r => r.Cuisine == cuisine);
    }

    public async Task<IEnumerable<Recipe>> SearchByNameAsync(string searchTerm)
    {
        return await FindAsync(r => r.Name.Contains(searchTerm));
    }
}
