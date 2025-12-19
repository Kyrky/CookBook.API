using MediatR;
using CookBook.Domain.Entities;
using CookBook.Domain.Exceptions;
using CookBook.Domain.Interfaces.Repositories;

namespace CookBook.Application.Features.Recipes.Commands.DeleteRecipe;

public class DeleteRecipeCommandHandler : IRequestHandler<DeleteRecipeCommand, Unit>
{
    private readonly IRecipeRepository _recipeRepository;

    public DeleteRecipeCommandHandler(
        IRecipeRepository recipeRepository)
    {
        _recipeRepository = recipeRepository;
    }

    public async Task<Unit> Handle(DeleteRecipeCommand request, CancellationToken cancellationToken)
    {
        var existingRecipe = await _recipeRepository.GetByIdAsync(request.Id);

        if (existingRecipe == null)
        {
            throw new RecipeNotFoundException(request.Id);
        }

        await _recipeRepository.DeleteAsync(request.Id);

        return Unit.Value;
    }
}