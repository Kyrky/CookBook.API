using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;
using MongoDB.Driver;

namespace CookBook.Infrastructure.Persistence.MongoDB.Repositories;

public class MealPlanRepository : BaseRepository<MealPlan>, IMealPlanRepository
{
    public MealPlanRepository(MongoDbContext context) : base(context, "MealPlans")
    {
    }

    public async Task<IEnumerable<MealPlan>> GetByUserIdAsync(Guid userId)
    {
        return await FindAsync(m => m.UserId == userId);
    }
}
