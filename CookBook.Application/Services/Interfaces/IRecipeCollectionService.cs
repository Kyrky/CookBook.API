using CookBook.Domain.Entities;

namespace CookBook.Application.Services.Interfaces;

public interface IRecipeCollectionService
{
    Task<RecipeCollection> CreateCollectionAsync(RecipeCollection collection);
    Task<List<RecipeCollection>> GetCollectionsByUserIdAsync(Guid userId);
    Task<RecipeCollection?> GetCollectionByIdAsync(Guid id);
    Task AddRecipeToCollectionAsync(Guid collectionId, Guid recipeId);
    Task RemoveRecipeFromCollectionAsync(Guid collectionId, Guid recipeId);
    Task DeleteCollectionAsync(Guid id);
}
