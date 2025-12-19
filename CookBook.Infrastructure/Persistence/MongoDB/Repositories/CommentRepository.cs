using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;
using MongoDB.Driver;

namespace CookBook.Infrastructure.Persistence.MongoDB.Repositories;

public class CommentRepository : BaseRepository<Comment>, ICommentRepository
{
    public CommentRepository(MongoDbContext context) : base(context, "Comments")
    {
    }

    public async Task<List<Comment>> GetByRecipeIdAsync(Guid recipeId)
    {
        return await FindAsync(x => x.RecipeId == recipeId).ContinueWith(t => t.Result.ToList());
    }
}
