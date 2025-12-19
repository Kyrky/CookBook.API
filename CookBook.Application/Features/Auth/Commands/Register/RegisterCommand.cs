using CookBook.Application.Features.Common;
using CookBook.Contracts.Features.Auth;

namespace CookBook.Application.Features.Auth.Commands.Register;

public class RegisterCommand : BaseCommand<AuthResponseDto>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}