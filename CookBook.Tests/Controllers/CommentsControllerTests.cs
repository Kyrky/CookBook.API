using System.Net;
using System.Net.Http.Json;
using CookBook.Contracts.Comments.Requests;
using CookBook.Contracts.Comments.Responses;
using CookBook.Contracts.Comments.Responses;
using FluentAssertions;
using Xunit;

namespace CookBook.Tests.Controllers;

public class CommentsControllerTests : IntegrationTestBase
{
    public CommentsControllerTests(IntegrationTestWebAppFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Create_Should_AddComment_And_ReturnResponse()
    {
        // Arrange
        var request = new CreateCommentRequest
        {
            RecipeId = Guid.NewGuid(),
            UserId = Guid.NewGuid(),
            Text = "Delicious recipe!",
            Rating = 5
        };

        // Act
        var response = await Client.PostAsJsonAsync("/api/Comments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var commentResponse = await response.Content.ReadFromJsonAsync<CommentResponse>();
        commentResponse.Should().NotBeNull();
        commentResponse!.Text.Should().Be(request.Text);
        commentResponse.Rating.Should().Be(request.Rating);
        commentResponse.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Get_Should_ReturnComments_ForRecipe()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var request = new CreateCommentRequest
        {
            RecipeId = recipeId,
            UserId = Guid.NewGuid(),
            Text = "Nice!",
            Rating = 4
        };
        await Client.PostAsJsonAsync("/api/Comments", request);

        // Act
        var response = await Client.GetAsync($"/api/Comments/{recipeId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var comments = await response.Content.ReadFromJsonAsync<List<CommentResponse>>();
        comments.Should().NotBeNull();
        comments.Should().ContainSingle(c => c.Text == "Nice!");
    }
}
