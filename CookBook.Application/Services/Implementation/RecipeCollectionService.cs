using CookBook.Application.Services.Interfaces;
using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;

namespace CookBook.Application.Services.Implementation;

public class RecipeCollectionService : IRecipeCollectionService
{
    private readonly IRecipeCollectionRepository _repository;

    public RecipeCollectionService(IRecipeCollectionRepository repository)
    {
        _repository = repository;
    }

    public async Task<RecipeCollection> CreateCollectionAsync(RecipeCollection collection)
    {
        collection.CreatedAt = DateTime.UtcNow;
        collection.UpdatedAt = DateTime.UtcNow;
        await _repository.AddAsync(collection);
        return collection;
    }

    public async Task<List<RecipeCollection>> GetCollectionsByUserIdAsync(Guid userId)
    {
        return await _repository.GetByUserIdAsync(userId);
    }

    public async Task<RecipeCollection?> GetCollectionByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task AddRecipeToCollectionAsync(Guid collectionId, Guid recipeId)
    {
        var collection = await _repository.GetByIdAsync(collectionId);
        if (collection == null) return;

        if (!collection.RecipeIds.Contains(recipeId))
        {
            collection.RecipeIds.Add(recipeId);
            collection.UpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(collection);
        }
    }

    public async Task RemoveRecipeFromCollectionAsync(Guid collectionId, Guid recipeId)
    {
        var collection = await _repository.GetByIdAsync(collectionId);
        if (collection == null) return;

        if (collection.RecipeIds.Contains(recipeId))
        {
            collection.RecipeIds.Remove(recipeId);
            collection.UpdatedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(collection);
        }
    }

    public async Task DeleteCollectionAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }
}
