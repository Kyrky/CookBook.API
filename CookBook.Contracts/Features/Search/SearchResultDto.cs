using CookBook.Contracts.Features.Recipes;

namespace CookBook.Contracts.Features.Search;

public class SearchResultDto
{
    public List<RecipeDto> Results { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}