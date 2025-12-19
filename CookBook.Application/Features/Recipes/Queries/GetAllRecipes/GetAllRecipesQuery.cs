using CookBook.Application.Features.Common;
using CookBook.Contracts.Features.Recipes;

namespace CookBook.Application.Features.Recipes.Queries.GetAllRecipes;

public class GetAllRecipesQuery : BaseQuery<PagedResult<RecipeDto>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Category { get; set; }
    public string? Cuisine { get; set; }
    public string? SearchTerm { get; set; }
}