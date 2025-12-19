using MediatR;
using CookBook.Application.Features.Search.Queries.SearchRecipes;
using CookBook.Application.Features.Common;
using CookBook.Contracts.Features.Search;
using CookBook.Contracts.Features.Recipes;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    private readonly IMediator _mediator;

    public SearchController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("recipes")]
    public async Task<ActionResult<PagedResult<RecipeDto>>> SearchRecipes(
        [FromQuery] string query,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? category = null,
        [FromQuery] string? cuisine = null,
        [FromQuery] int? maxPrepTime = null,
        [FromQuery] int? maxCookTime = null)
    {
        var searchQuery = new SearchRecipesQuery
        {
            Query = query,
            PageNumber = pageNumber,
            PageSize = pageSize,
            Category = category,
            Cuisine = cuisine,
            MaxPrepTime = maxPrepTime,
            MaxCookTime = maxCookTime
        };

        var result = await _mediator.Send(searchQuery);
        return Ok(result);
    }
}