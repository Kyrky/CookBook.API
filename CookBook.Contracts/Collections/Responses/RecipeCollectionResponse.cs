namespace CookBook.Contracts.Collections.Responses;

public class RecipeCollectionResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public List<Guid> RecipeIds { get; set; }
    public DateTime CreatedAt { get; set; }
}
