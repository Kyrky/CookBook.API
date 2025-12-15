using CookBook.Application.Services.Interfaces;
using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;

namespace CookBook.Application.Services.Implementation;

public class MealPlanService : IMealPlanService
{
    private readonly IMealPlanRepository _repository;

    public MealPlanService(IMealPlanRepository repository)
    {
        _repository = repository;
    }

    public async Task<MealPlan?> GetMealPlanByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<MealPlan>> GetMealPlansByUserIdAsync(Guid userId)
    {
        return await _repository.GetByUserIdAsync(userId);
    }

    public async Task<MealPlan> CreateMealPlanAsync(MealPlan mealPlan)
    {
        mealPlan.CreatedAt = DateTime.UtcNow;
        mealPlan.UpdatedAt = DateTime.UtcNow;
        
        await _repository.AddAsync(mealPlan);
        return mealPlan;
    }

    public async Task UpdateMealPlanAsync(MealPlan mealPlan)
    {
        mealPlan.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(mealPlan);
    }

    public async Task DeleteMealPlanAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }
}
