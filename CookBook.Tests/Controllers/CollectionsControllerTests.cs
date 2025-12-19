using System.Net;
using System.Net.Http.Json;
using CookBook.Contracts.Features.Collections;
using CookBook.API.Controllers;
using FluentAssertions;
using Xunit;
using MediatR;
using Moq;
using Microsoft.AspNetCore.Mvc;
using CookBook.Application.Features.Collections.Queries.GetAllCollections;

namespace CookBook.Tests.Controllers;

public class CollectionsControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly CollectionsController _controller;

    public CollectionsControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new CollectionsController(_mediatorMock.Object);
    }

    [Fact]
    public async Task GetAll_Should_ReturnCollections()
    {
        // Arrange
        var expectedCollections = new List<CollectionDto>
        {
            new() { Id = Guid.NewGuid(), Name = "My Favorites", Description = "Best recipes" },
            new() { Id = Guid.NewGuid(), Name = "Weekend Meals", Description = "Weekend recipes" }
        };

        _mediatorMock
            .Setup(x => x.Send(It.IsAny<GetAllCollectionsQuery>(), default))
            .ReturnsAsync(expectedCollections);

        // Act
        var result = await _controller.GetAll();

        // Assert
        result.Should().BeOfType<ActionResult<IEnumerable<CollectionDto>>>();

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var actualCollections = okResult.Value.Should().BeAssignableTo<IEnumerable<CollectionDto>>().Subject;

        actualCollections.Should().HaveCount(2);
        actualCollections.First().Name.Should().Be("My Favorites");
    }

    [Fact]
    public async Task GetAll_Should_HandleEmptyCollection()
    {
        // Arrange
        _mediatorMock
            .Setup(x => x.Send(It.IsAny<GetAllCollectionsQuery>(), default))
            .ReturnsAsync(new List<CollectionDto>());

        // Act
        var result = await _controller.GetAll();

        // Assert
        result.Should().BeOfType<ActionResult<IEnumerable<CollectionDto>>>();

        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var collections = okResult.Value.Should().BeAssignableTo<IEnumerable<CollectionDto>>().Subject;

        collections.Should().BeEmpty();
    }
}
