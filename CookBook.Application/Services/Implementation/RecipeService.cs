using CookBook.Application.Services.Interfaces;
using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;

namespace CookBook.Application.Services.Implementation;

public class RecipeService : IRecipeService
{
    private readonly IRecipeRepository _repository;

    public RecipeService(IRecipeRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Recipe>> GetAllRecipesAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Recipe?> GetRecipeByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<Recipe> CreateRecipeAsync(Recipe recipe)
    {
        // Тут может быть бизнес-логика (валидация, отправка уведомлений и т.д.)
        recipe.CreatedAt = DateTime.UtcNow;
        recipe.UpdatedAt = DateTime.UtcNow;
        
        await _repository.AddAsync(recipe);
        return recipe;
    }

    public async Task UpdateRecipeAsync(Recipe recipe)
    {
        recipe.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(recipe);
    }

    public async Task DeleteRecipeAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }
}
