using CookBook.Domain.Entities;

namespace CookBook.Domain.Interfaces.Repositories;

public interface IUserRepository : IRepository<User>
{
    // User-specific method
    Task<User?> GetByEmailAsync(string email);
}
