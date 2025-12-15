using CookBook.Application.Services.Implementation;
using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;
using FluentAssertions;
using Moq;
using Xunit;

namespace CookBook.Tests.Unit;

public class MealPlanServiceTests
{
    private readonly Mock<IMealPlanRepository> _repositoryMock;
    private readonly MealPlanService _sut;

    public MealPlanServiceTests()
    {
        _repositoryMock = new Mock<IMealPlanRepository>();
        _sut = new MealPlanService(_repositoryMock.Object);
    }

    [Fact]
    public async Task CreateMealPlanAsync_ShouldSetCreatedAt_AndCallAdd()
    {
        // Arrange
        var plan = new MealPlan
        {
            UserId = Guid.NewGuid(),
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(1)
        };

        // Act
        var result = await _sut.CreateMealPlanAsync(plan);

        // Assert
        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        _repositoryMock.Verify(x => x.AddAsync(plan), Times.Once);
    }

    [Fact]
    public async Task GetMealPlansByUserIdAsync_ShouldReturnPlans()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var plans = new List<MealPlan>
        {
            new MealPlan { UserId = userId },
            new MealPlan { UserId = userId }
        };

        _repositoryMock.Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync(plans);

        // Act
        var result = await _sut.GetMealPlansByUserIdAsync(userId);

        // Assert
        result.Should().HaveCount(2);
        _repositoryMock.Verify(x => x.GetByUserIdAsync(userId), Times.Once);
    }


    [Fact]
    public async Task UpdateMealPlanAsync_ShouldSetUpdatedAt_AndCallUpdate()
    {
        // Arrange
        var plan = new MealPlan { UserId = Guid.NewGuid() };

        // Act
        await _sut.UpdateMealPlanAsync(plan);

        // Assert
        plan.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        _repositoryMock.Verify(x => x.UpdateAsync(plan), Times.Once);
    }

    [Fact]
    public async Task DeleteMealPlanAsync_ShouldCallDelete()
    {
        // Arrange
        var id = Guid.NewGuid();

        // Act
        await _sut.DeleteMealPlanAsync(id);

        // Assert
        _repositoryMock.Verify(x => x.DeleteAsync(id), Times.Once);
    }
}
