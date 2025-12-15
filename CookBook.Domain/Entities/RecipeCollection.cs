using System;
using System.Collections.Generic;

namespace CookBook.Domain.Entities;

public class RecipeCollection
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<Guid> RecipeIds { get; set; } = new List<Guid>();
    
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
