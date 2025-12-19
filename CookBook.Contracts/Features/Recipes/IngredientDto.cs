namespace CookBook.Contracts.Features.Recipes;

public class IngredientDto
{
    public string Name { get; set; } = string.Empty;
    public double Amount { get; set; }
    public string Unit { get; set; } = string.Empty;
}