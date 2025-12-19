using CookBook.Contracts.Features.MealPlans;
using CookBook.API.Controllers;
using FluentAssertions;
using MediatR;
using Moq;
using Xunit;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.Tests.Controllers;

public class MealPlansControllerTests
{
    private readonly Mock<IMediator> _mediatorMock;
    private readonly MealPlansController _controller;

    public MealPlansControllerTests()
    {
        _mediatorMock = new Mock<IMediator>();
        _controller = new MealPlansController(_mediatorMock.Object);
    }

    [Fact]
    public void GetAll_Should_ReturnEmptyList_WhenNoMealPlans()
    {
        // Act
        var result = _controller.GetAll();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var mealPlans = okResult.Value.Should().BeAssignableTo<IEnumerable<MealPlanDto>>().Subject;

        mealPlans.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_Should_CreateController()
    {
        // Assert
        _controller.Should().NotBeNull();
    }
}