using CookBook.Domain.Entities;

namespace CookBook.Application.Services.Interfaces;

public interface IMealPlanService
{
    Task<MealPlan?> GetMealPlanByIdAsync(Guid id);
    Task<IEnumerable<MealPlan>> GetMealPlansByUserIdAsync(Guid userId);
    Task<MealPlan> CreateMealPlanAsync(MealPlan mealPlan);
    Task UpdateMealPlanAsync(MealPlan mealPlan);
    Task DeleteMealPlanAsync(Guid id);
}
