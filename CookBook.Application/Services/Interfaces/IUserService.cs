using CookBook.Domain.Entities;

namespace CookBook.Application.Services.Interfaces;

public interface IUserService
{
    Task<User?> GetUserByIdAsync(Guid id);
    Task<User?> GetUserByEmailAsync(string email);
    Task<User> CreateUserAsync(User user, string password); // Password will be hashed inside
    Task UpdateUserAsync(User user);
    Task DeleteUserAsync(Guid id);
    Task<bool> VerifyPasswordAsync(User user, string password);
}
