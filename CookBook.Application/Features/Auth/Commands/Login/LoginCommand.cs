using CookBook.Application.Features.Common;
using CookBook.Contracts.Features.Auth;

namespace CookBook.Application.Features.Auth.Commands.Login;

public class LoginCommand : BaseCommand<AuthResponseDto>
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}