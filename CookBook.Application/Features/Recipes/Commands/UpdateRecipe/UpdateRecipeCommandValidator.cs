using FluentValidation;
using CookBook.Contracts.Features.Recipes;

namespace CookBook.Application.Features.Recipes.Commands.UpdateRecipe;

public class UpdateRecipeCommandValidator : AbstractValidator<UpdateRecipeCommand>
{
    public UpdateRecipeCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Recipe name is required")
            .MaximumLength(100).WithMessage("Recipe name cannot exceed 100 characters");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required")
            .MaximumLength(50).WithMessage("Category cannot exceed 50 characters");

        RuleFor(x => x.Cuisine)
            .NotEmpty().WithMessage("Cuisine is required")
            .MaximumLength(50).WithMessage("Cuisine cannot exceed 50 characters");

        RuleFor(x => x.PrepTimeMinutes)
            .GreaterThan(0).WithMessage("Prep time must be greater than 0");

        RuleFor(x => x.CookTimeMinutes)
            .GreaterThan(0).WithMessage("Cook time must be greater than 0");

        RuleFor(x => x.Ingredients)
            .NotEmpty().WithMessage("At least one ingredient is required")
            .Must(i => i.Count > 0).WithMessage("Ingredients list cannot be empty");

        RuleForEach(x => x.Ingredients)
            .ChildRules(ingredient =>
            {
                ingredient.RuleFor(i => i.Name)
                    .NotEmpty().WithMessage("Ingredient name is required");
                ingredient.RuleFor(i => i.Amount)
                    .GreaterThan(0).WithMessage("Ingredient amount must be greater than 0");
                ingredient.RuleFor(i => i.Unit)
                    .NotEmpty().WithMessage("Ingredient unit is required");
            });

        RuleFor(x => x.Instructions)
            .NotEmpty().WithMessage("At least one instruction is required")
            .Must(i => i.Count > 0).WithMessage("Instructions list cannot be empty");

        RuleForEach(x => x.Instructions)
            .NotEmpty().WithMessage("Instruction cannot be empty")
            .MaximumLength(500).WithMessage("Instruction cannot exceed 500 characters");

        RuleFor(x => x.Nutrition)
            .NotNull().WithMessage("Nutrition information is required")
            .ChildRules(nutrition =>
            {
                nutrition.RuleFor(n => n.Calories)
                    .GreaterThanOrEqualTo(0).WithMessage("Calories cannot be negative");
                nutrition.RuleFor(n => n.Protein)
                    .GreaterThanOrEqualTo(0).WithMessage("Protein cannot be negative");
                nutrition.RuleFor(n => n.Fat)
                    .GreaterThanOrEqualTo(0).WithMessage("Fat cannot be negative");
                nutrition.RuleFor(n => n.Carbs)
                    .GreaterThanOrEqualTo(0).WithMessage("Carbs cannot be negative");
            });
    }
}