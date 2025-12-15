using CookBook.Domain.Entities;

namespace CookBook.Domain.Interfaces.Repositories;

public interface ICommentRepository
{
    Task<Comment?> GetByIdAsync(Guid id);
    Task<List<Comment>> GetByRecipeIdAsync(Guid recipeId);
    Task AddAsync(Comment comment);
    Task DeleteAsync(Guid id);
}
