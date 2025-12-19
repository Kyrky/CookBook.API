using MediatR;
using CookBook.Application.Features.Common;
using CookBook.Contracts.Features.Collections;

namespace CookBook.Application.Features.Collections.Queries.GetAllCollections;

public class GetAllCollectionsQueryHandler : IRequestHandler<GetAllCollectionsQuery, IEnumerable<CollectionDto>>
{
    public Task<IEnumerable<CollectionDto>> Handle(GetAllCollectionsQuery request, CancellationToken cancellationToken)
    {
        // TODO: Implement with actual collection repository
        var collections = new List<CollectionDto>();
        return Task.FromResult<IEnumerable<CollectionDto>>(collections);
    }
}