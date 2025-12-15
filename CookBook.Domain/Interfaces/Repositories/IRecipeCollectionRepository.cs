using CookBook.Domain.Entities;

namespace CookBook.Domain.Interfaces.Repositories;

public interface IRecipeCollectionRepository
{
    Task<RecipeCollection?> GetByIdAsync(Guid id);
    Task<List<RecipeCollection>> GetByUserIdAsync(Guid userId);
    Task AddAsync(RecipeCollection collection);
    Task UpdateAsync(RecipeCollection collection);
    Task DeleteAsync(Guid id);
}
