using CookBook.Application.Features.Common;
using MediatR;

namespace CookBook.Application.Features.Recipes.Commands.DeleteRecipe;

public class DeleteRecipeCommand : BaseCommand<Unit>
{
    public Guid Id { get; set; }
}