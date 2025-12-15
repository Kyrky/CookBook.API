namespace CookBook.Contracts.Comments.Requests;

public class CreateCommentRequest
{
    public Guid RecipeId { get; set; }
    public Guid UserId { get; set; }
    public string Text { get; set; }
    public int Rating { get; set; }
}
