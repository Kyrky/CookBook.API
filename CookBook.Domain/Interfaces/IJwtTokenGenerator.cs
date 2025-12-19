using CookBook.Domain.Entities;

namespace CookBook.Domain.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}