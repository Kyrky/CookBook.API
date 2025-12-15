using CookBook.Application.Services.Interfaces;
using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;

namespace CookBook.Application.Services.Implementation;

public class CollectionService : ICollectionService
{
    private readonly ICollectionRepository _repository;

    public CollectionService(ICollectionRepository repository)
    {
        _repository = repository;
    }

    public async Task<Collection> CreateCollectionAsync(Collection collection)
    {
        collection.CreatedAt = DateTime.UtcNow;
        collection.UpdatedAt = DateTime.UtcNow;
        await _repository.AddAsync(collection);
        return collection;
    }

    public async Task<List<Collection>> GetCollectionsByUserIdAsync(Guid userId)
    {
        return await _repository.GetByUserIdAsync(userId);
    }

    public async Task<Collection?> GetCollectionByIdAsync(Guid id)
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
