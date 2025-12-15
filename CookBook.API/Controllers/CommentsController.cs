using CookBook.Application.Services.Interfaces;
using CookBook.Contracts.Comments.Requests;
using CookBook.Contracts.Comments.Responses;
using CookBook.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CookBook.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpPost]
    public async Task<ActionResult<CommentResponse>> Create(CreateCommentRequest request)
    {
        var comment = new Comment
        {
            RecipeId = request.RecipeId,
            UserId = request.UserId,
            Text = request.Text,
            Rating = request.Rating
        };

        var createdForApi = await _commentService.AddCommentAsync(comment);

        var response = MapToResponse(createdForApi);
        return CreatedAtAction(nameof(Get), new { recipeId = response.RecipeId }, response);
    }

    [HttpGet("{recipeId}")]
    public async Task<ActionResult<List<CommentResponse>>> Get(Guid recipeId)
    {
        var comments = await _commentService.GetCommentsForRecipeAsync(recipeId);
        return Ok(comments.Select(MapToResponse));
    }

    private static CommentResponse MapToResponse(Comment comment)
    {
        return new CommentResponse
        {
            Id = comment.Id,
            RecipeId = comment.RecipeId,
            UserId = comment.UserId,
            Text = comment.Text,
            Rating = comment.Rating,
            CreatedAt = comment.CreatedAt
        };
    }
}
