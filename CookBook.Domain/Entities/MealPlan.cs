namespace CookBook.Domain.Entities;

public class MealPlan
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    
    // День недели -> Тип приема пищи (Завтрак/Обед/Ужин) -> RecipeId
    // Для простоты пока сделаем плоский список элементов плана
    public List<MealPlanItem> Items { get; set; } = new();

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class MealPlanItem
{
    public Guid RecipeId { get; set; }
    public string CreateRecipeNameSnapshot { get; set; } // Чтобы не делать лишний join при чтении
    public DateTime Date { get; set; }
    public string MealType { get; set; } // Breakfast, Lunch, Dinner, Snack
}
