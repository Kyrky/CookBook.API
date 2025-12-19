namespace CookBook.Domain.Exceptions;

public class UserNotFoundException : Exception
{
    public string Email { get; }

    public UserNotFoundException(string email)
        : base($"User with email {email} was not found")
    {
        Email = email;
    }

    public UserNotFoundException(string email, string message)
        : base(message)
    {
        Email = email;
    }

    public UserNotFoundException(string email, string message, Exception innerException)
        : base(message, innerException)
    {
        Email = email;
    }
}