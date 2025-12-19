namespace CookBook.Contracts.Features.MealPlans;

public class MealPlanDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<MealPlanItemDto> Items { get; set; } = new();
}

public class MealPlanItemDto
{
    public Guid Id { get; set; }
    public Guid RecipeId { get; set; }
    public string MealType { get; set; } = string.Empty;
    public DateTime Date { get; set; }
}