namespace CookBook.Domain.Exceptions;

public class RecipeNotFoundException : Exception
{
    public Guid RecipeId { get; }

    public RecipeNotFoundException(Guid recipeId)
        : base($"Recipe with ID {recipeId} was not found")
    {
        RecipeId = recipeId;
    }

    public RecipeNotFoundException(Guid recipeId, string message)
        : base(message)
    {
        RecipeId = recipeId;
    }

    public RecipeNotFoundException(Guid recipeId, string message, Exception innerException)
        : base(message, innerException)
    {
        RecipeId = recipeId;
    }
}