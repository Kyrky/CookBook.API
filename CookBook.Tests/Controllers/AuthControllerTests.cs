using System.Net;
using System.Net.Http.Json;
using CookBook.Contracts.Auth.Requests;
using CookBook.Contracts.Auth.Responses;
using CookBook.Contracts.Users.Requests;
using FluentAssertions;
using Xunit;

namespace CookBook.Tests.Controllers;

public class AuthControllerTests : IntegrationTestBase
{
    public AuthControllerTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Login_Should_ReturnToken_WhenCredentialsAreValid()
    {
        // Arrange - Create User first
        var email = $"auth_{Guid.NewGuid()}@example.com";
        var password = "password123";
        
        var registerRequest = new CreateUserRequest
        {
            FirstName = "Auth",
            LastName = "Tester",
            Email = email,
            Password = password
        };
        await Client.PostAsJsonAsync("/api/Users", registerRequest);

        var loginRequest = new LoginRequest
        {
            Email = email,
            Password = password
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Auth/login", loginRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
        authResponse.Should().NotBeNull();
        authResponse!.Token.Should().NotBeNullOrEmpty();
        authResponse.Email.Should().Be(email);
    }

    [Fact]
    public async Task Login_Should_ReturnUnauthorized_WhenPasswordIsInvalid()
    {
         // Arrange - Create User first
        var email = $"auth_fail_{Guid.NewGuid()}@example.com";
        var password = "password123";
        
        await Client.PostAsJsonAsync("/api/Users", new CreateUserRequest
        {
            FirstName = "Auth",
            LastName = "Tester",
            Email = email,
            Password = password
        });

        var loginRequest = new LoginRequest
        {
            Email = email,
            Password = "wrong_password"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Auth/login", loginRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
