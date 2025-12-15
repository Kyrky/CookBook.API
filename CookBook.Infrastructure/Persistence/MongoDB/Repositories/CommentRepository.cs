using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;
using MongoDB.Driver;

namespace CookBook.Infrastructure.Persistence.MongoDB.Repositories;

public class CommentRepository : ICommentRepository
{
    private readonly IMongoCollection<Comment> _collection;

    public CommentRepository(MongoDbContext context)
    {
        _collection = context.Comments;
    }

    public async Task<Comment?> GetByIdAsync(Guid id)
    {
        return await _collection.Find(x => x.Id == id).FirstOrDefaultAsync();
    }

    public async Task<List<Comment>> GetByRecipeIdAsync(Guid recipeId)
    {
        return await _collection.Find(x => x.RecipeId == recipeId).ToListAsync();
    }

    public async Task AddAsync(Comment comment)
    {
        await _collection.InsertOneAsync(comment);
    }

    public async Task DeleteAsync(Guid id)
    {
        await _collection.DeleteOneAsync(x => x.Id == id);
    }
}
