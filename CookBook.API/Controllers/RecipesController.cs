using MediatR;
using CookBook.Application.Features.Recipes.Commands.CreateRecipe;
using CookBook.Application.Features.Recipes.Commands.UpdateRecipe;
using CookBook.Application.Features.Recipes.Commands.DeleteRecipe;
using CookBook.Application.Features.Recipes.Queries.GetAllRecipes;
using CookBook.Application.Features.Recipes.Queries.GetRecipeById;
using CookBook.Application.Features.Common;
using CookBook.Contracts.Features.Recipes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly IMediator _mediator;

    public RecipesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<RecipeDto>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? category = null,
        [FromQuery] string? cuisine = null,
        [FromQuery] string? searchTerm = null)
    {
        var query = new GetAllRecipesQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            Category = category,
            Cuisine = cuisine,
            SearchTerm = searchTerm
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RecipeDto>> GetById(Guid id)
    {
        var query = new GetRecipeByIdQuery { Id = id };
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<ActionResult<RecipeDto>> Create([FromBody] CreateRecipeCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<ActionResult<RecipeDto>> Update(Guid id, [FromBody] UpdateRecipeCommand command)
    {
        command.Id = id;
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteRecipeCommand { Id = id };
        await _mediator.Send(command);
        return NoContent();
    }
}
