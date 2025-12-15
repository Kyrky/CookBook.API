using System;

namespace CookBook.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; } // Will store hashed password
    public string Role { get; set; } = "User"; // Simple role management

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
