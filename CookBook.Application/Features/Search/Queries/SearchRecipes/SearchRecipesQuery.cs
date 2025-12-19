using CookBook.Application.Features.Common;
using CookBook.Contracts.Features.Search;
using CookBook.Contracts.Features.Recipes;

namespace CookBook.Application.Features.Search.Queries.SearchRecipes;

public class SearchRecipesQuery : BaseQuery<PagedResult<RecipeDto>>
{
    public string Query { get; set; } = string.Empty;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Category { get; set; }
    public string? Cuisine { get; set; }
    public int? MaxPrepTime { get; set; }
    public int? MaxCookTime { get; set; }
}