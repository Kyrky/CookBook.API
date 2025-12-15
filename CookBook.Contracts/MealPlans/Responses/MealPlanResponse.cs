using CookBook.Contracts.MealPlans.Requests; // Reuse Item DTo

namespace CookBook.Contracts.MealPlans.Responses;

public class MealPlanResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public List<MealPlanItemDto> Items { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
