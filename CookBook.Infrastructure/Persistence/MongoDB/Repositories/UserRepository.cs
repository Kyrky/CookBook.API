using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;
using MongoDB.Driver;
using System.Linq.Expressions;

namespace CookBook.Infrastructure.Persistence.MongoDB.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(MongoDbContext context) : base(context, "Users")
    {
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await FindAsync(u => u.Email == email).ContinueWith(t => t.Result.FirstOrDefault());
    }
}
