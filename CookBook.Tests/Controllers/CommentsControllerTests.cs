using System.Net;
using System.Net.Http.Json;
using CookBook.Contracts.Features.Comments;
using CookBook.API.Controllers;
using FluentAssertions;
using Xunit;
using MediatR;
using Moq;
using Microsoft.AspNetCore.Mvc;
using CookBook.Application.Features.Comments.Queries.GetAllComments;

namespace CookBook.Tests.Controllers;

public class CommentsControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly CommentsController _controller;

    public CommentsControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new CommentsController(_mediatorMock.Object);
    }

    [Fact]
    public async Task GetAll_Should_ReturnComments()
    {
        // Arrange
        var expectedComments = new List<CommentDto>
        {
            new() { Id = Guid.NewGuid(), RecipeId = Guid.NewGuid(), UserId = Guid.NewGuid(), Content = "Great recipe!" },
            new() { Id = Guid.NewGuid(), RecipeId = Guid.NewGuid(), UserId = Guid.NewGuid(), Content = "Love it!" }
        };

        _mediatorMock
            .Setup(x => x.Send(It.IsAny<GetAllCommentsQuery>(), default))
            .ReturnsAsync(expectedComments);

        // Act
        var result = await _controller.GetAll();

        // Assert
        result.Should().BeOfType<ActionResult<IEnumerable<CommentDto>>>();

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var actualComments = okResult.Value.Should().BeAssignableTo<IEnumerable<CommentDto>>().Subject;

        actualComments.Should().HaveCount(2);
        actualComments.First().Content.Should().Be("Great recipe!");
    }

    [Fact]
    public async Task GetAll_WithRecipeId_Should_FilterComments()
    {
        // Arrange
        var recipeId = Guid.NewGuid();
        var expectedComments = new List<CommentDto>
        {
            new() { Id = Guid.NewGuid(), RecipeId = recipeId, Content = "Comment for specific recipe" }
        };

        _mediatorMock
            .Setup(x => x.Send(It.IsAny<GetAllCommentsQuery>(), default))
            .ReturnsAsync(expectedComments);

        // Act
        var result = await _controller.GetAll(recipeId);

        // Assert
        result.Should().BeOfType<ActionResult<IEnumerable<CommentDto>>>();

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var comments = okResult.Value.Should().BeAssignableTo<IEnumerable<CommentDto>>().Subject;

        comments.Should().HaveCount(1);
        comments.First().RecipeId.Should().Be(recipeId);
    }

    [Fact]
    public async Task GetAll_Should_HandleEmptyComments()
    {
        // Arrange
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<GetAllCommentsQuery>(), default))
            .ReturnsAsync(new List<CommentDto>());

        // Act
        var result = await _controller.GetAll();

        // Assert
        result.Should().BeOfType<ActionResult<IEnumerable<CommentDto>>>();

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var comments = okResult.Value.Should().BeAssignableTo<IEnumerable<CommentDto>>().Subject;

        comments.Should().BeEmpty();
    }
}