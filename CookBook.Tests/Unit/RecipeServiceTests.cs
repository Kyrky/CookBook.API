using CookBook.Application.Services.Implementation;
using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;
using CookBook.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace CookBook.Tests.Unit;

public class RecipeServiceTests
{
    private readonly Mock<IRecipeRepository> _recipeRepositoryMock;
    private readonly RecipeService _sut; // System Under Test

    public RecipeServiceTests()
    {
        _recipeRepositoryMock = new Mock<IRecipeRepository>();
        _sut = new RecipeService(_recipeRepositoryMock.Object);
    }

    [Fact]
    public async Task GetRecipeByIdAsync_ShouldReturnRecipe_WhenExists()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var expectedRecipe = new Recipe
        {
            Id = recipeId,
            Name = "Test",
            Description = "Desc",
            ImageUrl = "url",
            Category = "cat",
            Cuisine = "cuisine",
            PrepTimeMinutes = 10,
            CookTimeMinutes = 10,
            Nutrition = new Nutrition(),
            Ingredients = new List<Ingredient>(),
            Instructions = new List<string>()
        };

        _recipeRepositoryMock.Setup(x => x.GetByIdAsync(recipeId))
            .ReturnsAsync(expectedRecipe);

        // Act
        var result = await _sut.GetRecipeByIdAsync(recipeId);

        // Assert
        result.Should().BeEquivalentTo(expectedRecipe);
        _recipeRepositoryMock.Verify(x => x.GetByIdAsync(recipeId), Times.Once);
    }

    [Fact]
    public async Task CreateRecipeAsync_ShouldCallAddAsync_AndSetTimestamps()
    {
        // Arrange
        var recipe = new Recipe
        {
            Name = "Test",
            Description = "Desc",
            ImageUrl = "url",
            Category = "cat",
            Cuisine = "cuisine",
            PrepTimeMinutes = 10,
            CookTimeMinutes = 10,
            Nutrition = new Nutrition(),
            Ingredients = new List<Ingredient>(),
            Instructions = new List<string>()
        };

        // Act
        await _sut.CreateRecipeAsync(recipe);

        // Assert
        recipe.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        _recipeRepositoryMock.Verify(x => x.AddAsync(recipe), Times.Once);
    }

    [Fact]
    public async Task UpdateRecipeAsync_ShouldCallUpdate_AndSetUpdatedAt()
    {
        // Arrange
        var recipe = new Recipe { Name = "Updated" };

        // Act
        await _sut.UpdateRecipeAsync(recipe);

        // Assert
        recipe.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        _recipeRepositoryMock.Verify(x => x.UpdateAsync(recipe), Times.Once);
    }

    [Fact]
    public async Task DeleteRecipeAsync_ShouldCallDelete()
    {
        // Arrange
        var recipeId = Guid.NewGuid();

        // Act
        await _sut.DeleteRecipeAsync(recipeId);

        // Assert
        _recipeRepositoryMock.Verify(x => x.DeleteAsync(recipeId), Times.Once);
    }
}
