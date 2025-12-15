using CookBook.Application.Services.Interfaces;
using CookBook.Contracts.Collections.Requests;
using CookBook.Contracts.Collections.Responses;
using CookBook.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CollectionsController : ControllerBase
{
    private readonly ICollectionService _service;

    public CollectionsController(ICollectionService service)
    {
        _service = service;
    }

    [HttpPost]
    public async Task<ActionResult<CollectionResponse>> Create(CreateCollectionRequest request)
    {
        var collection = new Collection
        {
            UserId = request.UserId,
            Name = request.Name,
            Description = request.Description
        };

        var created = await _service.CreateCollectionAsync(collection);
        return Ok(MapToResponse(created));
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<List<CollectionResponse>>> GetByUser(Guid userId)
    {
        var collections = await _service.GetCollectionsByUserIdAsync(userId);
        return Ok(collections.Select(MapToResponse));
    }

    [HttpPost("{id}/recipes")]
    public async Task<IActionResult> AddRecipe(Guid id, [FromBody] AddRecipeToCollectionRequest request)
    {
        await _service.AddRecipeToCollectionAsync(id, request.RecipeId);
        return Ok();
    }

    private static CollectionResponse MapToResponse(Collection collection)
    {
        return new CollectionResponse
        {
            Id = collection.Id,
            UserId = collection.UserId,
            Name = collection.Name,
            Description = collection.Description,
            RecipeIds = collection.RecipeIds,
            CreatedAt = collection.CreatedAt
        };
    }
}
