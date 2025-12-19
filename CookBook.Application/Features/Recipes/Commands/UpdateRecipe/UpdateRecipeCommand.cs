using CookBook.Application.Features.Common;
using CookBook.Contracts.Features.Recipes;

namespace CookBook.Application.Features.Recipes.Commands.UpdateRecipe;

public class UpdateRecipeCommand : BaseCommand<RecipeDto>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Cuisine { get; set; } = string.Empty;
    public int PrepTimeMinutes { get; set; }
    public int CookTimeMinutes { get; set; }
    public NutritionDto Nutrition { get; set; } = new();
    public List<IngredientDto> Ingredients { get; set; } = new();
    public List<string> Instructions { get; set; } = new();
}