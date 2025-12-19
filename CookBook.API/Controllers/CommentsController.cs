using MediatR;
using CookBook.Application.Features.Comments.Queries.GetAllComments;
using CookBook.Contracts.Features.Comments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly IMediator _mediator;

    public CommentsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CommentDto>>> GetAll(Guid? recipeId = null)
    {
        var query = new GetAllCommentsQuery { RecipeId = recipeId };
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}