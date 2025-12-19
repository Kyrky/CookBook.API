using CookBook.Contracts.Features.Search;

namespace CookBook.Application.Features.Common.Interfaces;

public interface ISearchService
{
    Task<SearchResultDto> SearchRecipesAsync(
        string query,
        string? category = null,
        string? cuisine = null,
        int? maxPrepTime = null,
        int? maxCookTime = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);
}