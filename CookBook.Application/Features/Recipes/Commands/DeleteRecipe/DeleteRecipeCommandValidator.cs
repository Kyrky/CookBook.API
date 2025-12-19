using FluentValidation;

namespace CookBook.Application.Features.Recipes.Commands.DeleteRecipe;

public class DeleteRecipeCommandValidator : AbstractValidator<DeleteRecipeCommand>
{
    public DeleteRecipeCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Recipe ID is required")
            .NotEqual(Guid.Empty).WithMessage("Recipe ID cannot be empty");
    }
}