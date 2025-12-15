using System.Net;
using System.Net.Http.Json;
using CookBook.Contracts.Collections.Requests;
using CookBook.Contracts.Collections.Responses;
using CookBook.Contracts.Collections.Responses;
using FluentAssertions;
using Xunit;

namespace CookBook.Tests.Controllers;

public class CollectionsControllerTests : IntegrationTestBase
{
    public CollectionsControllerTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Create_Should_CreateCollection()
    {
        // Arrange
        var request = new CreateCollectionRequest
        {
            UserId = Guid.NewGuid(),
            Name = "My Favorites",
            Description = "Best recipes ever"
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Collections", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var collection = await response.Content.ReadFromJsonAsync<CollectionResponse>();
        collection.Should().NotBeNull();
        collection!.Name.Should().Be(request.Name);
        collection.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task AddRecipe_Should_AddRecipeIdToCollection()
    {
        // Arrange - Create collection first
        var createRequest = new CreateCollectionRequest
        {
            UserId = Guid.NewGuid(),
            Name = "Weekend Dinner",
            Description = null
        };
        var createResponse = await Client.PostAsJsonAsync("/api/Collections", createRequest);
        var collection = await createResponse.Content.ReadFromJsonAsync<CollectionResponse>();
        
        var recipeId = Guid.NewGuid();
        var addRequest = new AddRecipeToCollectionRequest { RecipeId = recipeId };

        // Act
        var response = await Client.PostAsJsonAsync($"/api/Collections/{collection!.Id}/recipes", addRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify it was added
        var getResponse = await Client.GetAsync($"/api/Collections/user/{createRequest.UserId}");
        var collections = await getResponse.Content.ReadFromJsonAsync<List<CollectionResponse>>();
        
        var updatedCollection = collections!.First(c => c.Id == collection.Id);
        updatedCollection.RecipeIds.Should().Contain(recipeId);
    }
}
