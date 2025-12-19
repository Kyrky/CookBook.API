using CookBook.Domain.Entities;

namespace CookBook.Domain.Interfaces.Repositories;

public interface ICommentRepository : IRepository<Comment>
{
    Task<List<Comment>> GetByRecipeIdAsync(Guid recipeId);
}
