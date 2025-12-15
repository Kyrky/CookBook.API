using CookBook.Domain.Entities;

namespace CookBook.Application.Services.Interfaces;

public interface IJwtTokenGenerator
{
    string GeneratepToken(User user);
}
