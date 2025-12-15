using CookBook.Domain.Entities;

namespace CookBook.Domain.Interfaces.Repositories;

public interface IMealPlanRepository
{
    Task<MealPlan?> GetByIdAsync(Guid id);
    Task<IEnumerable<MealPlan>> GetByUserIdAsync(Guid userId);
    Task AddAsync(MealPlan mealPlan);
    Task UpdateAsync(MealPlan mealPlan);
    Task DeleteAsync(Guid id);
}
