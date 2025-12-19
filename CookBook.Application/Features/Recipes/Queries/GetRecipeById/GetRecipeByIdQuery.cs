using CookBook.Application.Features.Common;
using CookBook.Contracts.Features.Recipes;

namespace CookBook.Application.Features.Recipes.Queries.GetRecipeById;

public class GetRecipeByIdQuery : BaseQuery<RecipeDto>
{
    public Guid Id { get; set; }
}