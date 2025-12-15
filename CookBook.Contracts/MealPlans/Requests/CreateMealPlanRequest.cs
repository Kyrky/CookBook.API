using CookBook.Domain.Entities;

namespace CookBook.Contracts.MealPlans.Requests;

public class CreateMealPlanRequest
{
    public Guid UserId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public List<MealPlanItemDto> Items { get; set; } = new();
}

public class MealPlanItemDto
{
    public Guid RecipeId { get; set; }
    public string CreateRecipeNameSnapshot { get; set; }
    public DateTime Date { get; set; }
    public string MealType { get; set; }
}
