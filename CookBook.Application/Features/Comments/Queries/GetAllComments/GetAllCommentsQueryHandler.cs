using MediatR;
using CookBook.Application.Features.Common;
using CookBook.Contracts.Features.Comments;

namespace CookBook.Application.Features.Comments.Queries.GetAllComments;

public class GetAllCommentsQueryHandler : IRequestHandler<GetAllCommentsQuery, IEnumerable<CommentDto>>
{
    public Task<IEnumerable<CommentDto>> Handle(GetAllCommentsQuery request, CancellationToken cancellationToken)
    {
        // TODO: Implement with actual comment repository
        var comments = new List<CommentDto>();
        return Task.FromResult<IEnumerable<CommentDto>>(comments);
    }
}