using System.Net;
using System.Net.Http.Json;
using CookBook.Contracts.MealPlans.Requests;
using CookBook.Contracts.MealPlans.Responses;
using FluentAssertions;
using Xunit;

namespace CookBook.Tests;

public class MealPlansControllerTests : IntegrationTestBase
{
    public MealPlansControllerTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Create_Should_AddMealPlan()
    {
        // Arrange
        var request = new CreateMealPlanRequest
        {
            UserId = Guid.NewGuid(),
            StartDate = DateTime.UtcNow,
            EndDate = DateTime.UtcNow.AddDays(7),
            Items = new List<MealPlanItemDto>
            {
                new()
                {
                    RecipeId = Guid.NewGuid(),
                    CreateRecipeNameSnapshot = "Test Recipe",
                    Date = DateTime.UtcNow,
                    MealType = "Lunch"
                }
            }
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/MealPlans", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var planResponse = await response.Content.ReadFromJsonAsync<MealPlanResponse>();
        planResponse.Should().NotBeNull();
        planResponse!.UserId.Should().Be(request.UserId);
        planResponse.Items.Should().HaveCount(1);
    }
}
