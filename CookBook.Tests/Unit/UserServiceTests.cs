using CookBook.Application.Services.Implementation;
using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace CookBook.Tests.Unit;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _sut = new UserService(_userRepositoryMock.Object);
    }

    [Fact]
    public async Task CreateUserAsync_ShouldHashPassword_AndAddUser()
    {
        // Arrange
        var user = new User { Email = "test@example.com" };
        var password = "plain_password";

        // Act
        var result = await _sut.CreateUserAsync(user, password);

        // Assert
        result.PasswordHash.Should().NotBe(password); // Should be hashed
        result.PasswordHash.Should().NotBeNullOrEmpty();
        _userRepositoryMock.Verify(x => x.AddAsync(user), Times.Once);
    }

    [Fact]
    public async Task CreateUserAsync_ShouldThrow_IfEmailExists()
    {
        // Arrange
        var user = new User { Email = "existing@example.com" };
        _userRepositoryMock.Setup(x => x.GetByEmailAsync(user.Email))
            .ReturnsAsync(new User()); // Exists

        // Act
        Func<Task> act = async () => await _sut.CreateUserAsync(user, "password");

        // Assert
        await act.Should().ThrowAsync<Exception>().WithMessage("*exists*");
        _userRepositoryMock.Verify(x => x.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task VerifyPasswordAsync_ShouldReturnTrue_ForCorrectPassword()
    {
        // Arrange
        var password = "my_secret_password";
        // Create a real hash using same library logic (BCrypt)
        var hash = BCrypt.Net.BCrypt.HashPassword(password);
        var user = new User { PasswordHash = hash };

        // Act
        var isValid = await _sut.VerifyPasswordAsync(user, password);

        // Assert
        isValid.Should().BeTrue();
    }

    [Fact]
    public async Task VerifyPasswordAsync_ShouldReturnFalse_ForWrongPassword()
    {
        // Arrange
        var password = "my_secret_password";
        var hash = BCrypt.Net.BCrypt.HashPassword(password);
        var user = new User { PasswordHash = hash };

        // Act
        var isValid = await _sut.VerifyPasswordAsync(user, "wrong_password");

        // Assert
        isValid.Should().BeFalse();
    }
}
