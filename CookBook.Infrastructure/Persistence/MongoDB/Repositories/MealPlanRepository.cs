using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;
using MongoDB.Driver;

namespace CookBook.Infrastructure.Persistence.MongoDB.Repositories;

public class MealPlanRepository : IMealPlanRepository
{
    private readonly MongoDbContext _context;

    public MealPlanRepository(MongoDbContext context)
    {
        _context = context;
    }

    public async Task<MealPlan?> GetByIdAsync(Guid id)
    {
        return await _context.MealPlans
            .Find(m => m.Id == id)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<MealPlan>> GetByUserIdAsync(Guid userId)
    {
        return await _context.MealPlans
            .Find(m => m.UserId == userId)
            .ToListAsync();
    }

    public async Task AddAsync(MealPlan mealPlan)
    {
        await _context.MealPlans.InsertOneAsync(mealPlan);
    }

    public async Task UpdateAsync(MealPlan mealPlan)
    {
        await _context.MealPlans.ReplaceOneAsync(m => m.Id == mealPlan.Id, mealPlan);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _context.MealPlans.DeleteOneAsync(m => m.Id == id);
    }
}
