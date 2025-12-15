using CookBook.Domain.Entities;

namespace CookBook.Application.Services.Interfaces;

public interface ICollectionService
{
    Task<Collection> CreateCollectionAsync(Collection collection);
    Task<List<Collection>> GetCollectionsByUserIdAsync(Guid userId);
    Task<Collection?> GetCollectionByIdAsync(Guid id);
    Task AddRecipeToCollectionAsync(Guid collectionId, Guid recipeId);
    Task RemoveRecipeFromCollectionAsync(Guid collectionId, Guid recipeId);
    Task DeleteCollectionAsync(Guid id);
}
