using CookBook.Domain.Entities;

namespace CookBook.Domain.Interfaces.Repositories;

public interface IMealPlanRepository : IRepository<MealPlan>
{
    Task<IEnumerable<MealPlan>> GetByUserIdAsync(Guid userId);
}
