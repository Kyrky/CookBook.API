using CookBook.Domain.Entities;

namespace CookBook.Application.Services.Interfaces;

public interface ICommentService
{
    Task<Comment> AddCommentAsync(Comment comment);
    Task<List<Comment>> GetCommentsForRecipeAsync(Guid recipeId);
    Task DeleteCommentAsync(Guid id);
}
