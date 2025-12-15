using System.Net;
using System.Net.Http.Json;
using CookBook.Contracts.Users.Requests;
using CookBook.Contracts.Users.Responses;
using CookBook.Contracts.Users.Responses;
using FluentAssertions;
using Xunit;

namespace CookBook.Tests.Controllers;

public class UsersControllerTests : IntegrationTestBase
{
    public UsersControllerTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Register_Should_CreateUser_And_ReturnResponse()
    {
        // Arrange
        var request = new CreateUserRequest
        {
            FirstName = "Test",
            LastName = "User",
            Email = $"test_{Guid.NewGuid()}@example.com",
            Password = "password123"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Users", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var userResponse = await response.Content.ReadFromJsonAsync<UserResponse>();
        userResponse.Should().NotBeNull();
        userResponse!.Email.Should().Be(request.Email);
        userResponse.Id.Should().NotBeEmpty();
        userResponse.Role.Should().Be("User");
    }
}
