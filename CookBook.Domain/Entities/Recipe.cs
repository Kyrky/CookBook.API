using CookBook.Domain.ValueObjects;

namespace CookBook.Domain.Entities;

public class Recipe
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public string ImageUrl { get; set; } 
    

    public string Category { get; set; } 
    public string Cuisine { get; set; }
    

    public int PrepTimeMinutes { get; set; }
    public int CookTimeMinutes { get; set; }


    public Nutrition Nutrition { get; set; }

  
    public List<Ingredient> Ingredients { get; set; } = new();

  
    public List<string> Instructions { get; set; } = new();

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}