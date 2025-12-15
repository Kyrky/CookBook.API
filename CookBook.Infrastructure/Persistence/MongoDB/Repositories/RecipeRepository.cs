using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;
using MongoDB.Driver;

namespace CookBook.Infrastructure.Persistence.MongoDB.Repositories;

public class RecipeRepository : IRecipeRepository
{
    private readonly MongoDbContext _context;

    public RecipeRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<Recipe?> GetByIdAsync(Guid id)
    {
        return await _context.Recipes
            .Find(r => r.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Recipe>> GetAllAsync()
    {
        // В реальном проекте тут нужна пагинация, но пока вернем все
        return await _context.Recipes
            .Find(_ => true)
            .ToListAsync();
    }

    public async Task AddAsync(Recipe recipe)
    {
        await _context.Recipes.InsertOneAsync(recipe);
    }

    public async Task UpdateAsync(Recipe recipe)
    {
        await _context.Recipes.ReplaceOneAsync(r => r.Id == recipe.Id, recipe);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _context.Recipes.DeleteOneAsync(r => r.Id == id);
    }
}
