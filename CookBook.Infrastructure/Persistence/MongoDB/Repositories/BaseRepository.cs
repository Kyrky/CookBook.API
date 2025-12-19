using System.Linq.Expressions;
using CookBook.Domain.Interfaces.Repositories;
using MongoDB.Driver;

namespace CookBook.Infrastructure.Persistence.MongoDB.Repositories;

public abstract class BaseRepository<T> : IRepository<T>, IPagedRepository<T> where T : class
{
    protected readonly IMongoCollection<T> _collection;

    protected BaseRepository(MongoDbContext context, string collectionName)
    {
        _collection = context.Database.GetCollection<T>(collectionName);
    }

    public virtual async Task<T?> GetByIdAsync(Guid id)
    {
        var filter = Builders<T>.Filter.Eq("Id", id);
        return await _collection.Find(filter).FirstOrDefaultAsync();
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _collection.Find(_ => true).ToListAsync();
    }

    public virtual async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> filter)
    {
        return await _collection.Find(filter).ToListAsync();
    }

    public virtual async Task AddAsync(T entity)
    {
        await _collection.InsertOneAsync(entity);
    }

    public virtual async Task AddRangeAsync(IEnumerable<T> entities)
    {
        await _collection.InsertManyAsync(entities);
    }

    public virtual async Task UpdateAsync(T entity)
    {
        var idProperty = typeof(T).GetProperty("Id");
        if (idProperty?.GetValue(entity) is Guid id)
        {
            var filter = Builders<T>.Filter.Eq("Id", id);
            await _collection.ReplaceOneAsync(filter, entity);
        }
        else
        {
            throw new InvalidOperationException("Entity must have an Id property of type Guid");
        }
    }

    public virtual async Task DeleteAsync(Guid id)
    {
        var filter = Builders<T>.Filter.Eq("Id", id);
        await _collection.DeleteOneAsync(filter);
    }

    public virtual async Task DeleteAsync(Expression<Func<T, bool>> filter)
    {
        await _collection.DeleteManyAsync(filter);
    }

    public virtual async Task<long> CountAsync(Expression<Func<T, bool>>? filter = null)
    {
        if (filter == null)
            return await _collection.CountDocumentsAsync(_ => true);

        return await _collection.CountDocumentsAsync(filter);
    }

    public virtual async Task<bool> ExistsAsync(Guid id)
    {
        var filter = Builders<T>.Filter.Eq("Id", id);
        return await _collection.CountDocumentsAsync(filter) > 0;
    }

    public virtual async Task<bool> ExistsAsync(Expression<Func<T, bool>> filter)
    {
        return await _collection.CountDocumentsAsync(filter) > 0;
    }

    public virtual async Task<(IEnumerable<T> Items, long TotalCount)> GetPagedAsync(
        Expression<Func<T, bool>>? filter = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        filter ??= _ => true;
        var skip = (pageNumber - 1) * pageSize;

        var itemsTask = _collection
            .Find(filter)
            .Skip(skip)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        var countTask = _collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

        await Task.WhenAll(itemsTask, countTask);

        return (itemsTask.Result, countTask.Result);
    }
}