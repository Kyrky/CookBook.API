using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;
using MongoDB.Driver;

namespace CookBook.Infrastructure.Persistence.MongoDB.Repositories;

public class CollectionRepository : ICollectionRepository
{
    private readonly IMongoCollection<Collection> _collection;

    public CollectionRepository(MongoDbContext context)
    {
        _collection = context.Collections;
    }

    public async Task<Collection?> GetByIdAsync(Guid id)
    {
        return await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
    }

    public async Task<List<Collection>> GetByUserIdAsync(Guid userId)
    {
        return await _collection.Find(x => x.UserId == userId).ToListAsync();
    }

    public async Task AddAsync(Collection collection)
    {
        await _collection.InsertOneAsync(collection);
    }

    public async Task UpdateAsync(Collection collection)
    {
        await _collection.ReplaceOneAsync(x => x.Id == collection.Id, collection);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _collection.DeleteOneAsync(x => x.Id == id);
    }
}
