using CookBook.Domain.Entities;

namespace CookBook.Domain.Interfaces.Repositories;

public interface ICollectionRepository : IRepository<Collection>
{
    Task<List<Collection>> GetByUserIdAsync(Guid userId);
}
