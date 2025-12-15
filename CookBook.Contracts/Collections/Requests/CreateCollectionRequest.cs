namespace CookBook.Contracts.Collections.Requests;

public class CreateCollectionRequest
{
    public Guid UserId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
}
