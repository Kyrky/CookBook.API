using System.Net;
using System.Net.Http.Json;
using CookBook.Contracts.Recipes.Requests;
using CookBook.Contracts.Recipes.Responses;
using CookBook.Domain.Entities;
using CookBook.Domain.ValueObjects;
using FluentAssertions;
using MongoDB.Driver;
using Xunit;

namespace CookBook.Tests;

public class RecipesControllerTests : IntegrationTestBase
{
    public RecipesControllerTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Create_Should_AddRecipeToDatabase()
    {
        // Arrange
        var request = new CreateRecipeRequest
        {
            Name = "Integration Test Recipe",
            Description = "Delicious test recipe",
            ImageUrl = "http://example.com/img.jpg",
            Category = "Test",
            Cuisine = "TestCuisine",
            PrepTimeMinutes = 10,
            CookTimeMinutes = 20,
            Nutrition = new CookBook.Domain.ValueObjects.Nutrition
            {
                Calories = 100,
                Protein = 10,
                Fat = 5,
                Carbs = 15
            },
            Ingredients = new List<CookBook.Domain.ValueObjects.Ingredient>
            {
                new() { Name = "Test Item", Amount = 1, Unit = "kg" }
            },
            Instructions = new List<string> { "Step 1", "Step 2" }
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Recipes", request);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var recipeResponse = await response.Content.ReadFromJsonAsync<RecipeResponse>();
        recipeResponse.Should().NotBeNull();
        recipeResponse!.Name.Should().Be(request.Name);
        recipeResponse.Id.Should().NotBeEmpty();

        // Verify DB
        var dbRecipe = await DbContext.Recipes.Find(r => r.Id == recipeResponse.Id).FirstOrDefaultAsync();
        dbRecipe.Should().NotBeNull();
        dbRecipe.Name.Should().Be(request.Name);
    }

    [Fact]
    public async Task GetAll_Should_ReturnRecipes()
    {
        // Arrange
        // Create a recipe first
        var request = new CreateRecipeRequest
        {
            Name = "Test Recipe 2",
            Description = "Desc",
            Instructions = new List<string>()
        };
        await Client.PostAsJsonAsync("/api/Recipes", request);

        // Act
        var response = await Client.GetAsync("/api/Recipes");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var recipes = await response.Content.ReadFromJsonAsync<IEnumerable<RecipeResponse>>();
        recipes.Should().NotBeNullOrEmpty();
    }
}
