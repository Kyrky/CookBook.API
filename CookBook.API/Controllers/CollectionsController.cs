using MediatR;
using CookBook.Application.Features.Collections.Queries.GetAllCollections;
using CookBook.Contracts.Features.Collections;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CollectionsController : ControllerBase
{
    private readonly IMediator _mediator;

    public CollectionsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CollectionDto>>> GetAll()
    {
        var query = new GetAllCollectionsQuery();
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}