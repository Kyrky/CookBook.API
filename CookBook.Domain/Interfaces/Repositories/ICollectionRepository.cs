using CookBook.Domain.Entities;

namespace CookBook.Domain.Interfaces.Repositories;

public interface ICollectionRepository
{
    Task<Collection?> GetByIdAsync(Guid id);
    Task<List<Collection>> GetByUserIdAsync(Guid userId);
    Task AddAsync(Collection collection);
    Task UpdateAsync(Collection collection);
    Task DeleteAsync(Guid id);
}
