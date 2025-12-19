using CookBook.Application.Features.Common;
using CookBook.Contracts.Features.Comments;

namespace CookBook.Application.Features.Comments.Queries.GetAllComments;

public class GetAllCommentsQuery : BaseQuery<IEnumerable<CommentDto>>
{
    public Guid? RecipeId { get; set; }
}