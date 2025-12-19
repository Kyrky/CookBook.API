using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;
using MongoDB.Driver;

namespace CookBook.Infrastructure.Persistence.MongoDB.Repositories;

public class CollectionRepository : BaseRepository<Collection>, ICollectionRepository
{
    public CollectionRepository(MongoDbContext context) : base(context, "Collections")
    {
    }

    public async Task<List<Collection>> GetByUserIdAsync(Guid userId)
    {
        return await FindAsync(x => x.UserId == userId).ContinueWith(t => t.Result.ToList());
    }
}
