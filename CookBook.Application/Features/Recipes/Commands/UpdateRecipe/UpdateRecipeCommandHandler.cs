using MediatR;
using CookBook.Contracts.Features.Recipes;
using CookBook.Domain.Entities;
using CookBook.Domain.ValueObjects;
using CookBook.Domain.Exceptions;
using CookBook.Domain.Interfaces.Repositories;
using AutoMapper;

namespace CookBook.Application.Features.Recipes.Commands.UpdateRecipe;

public class UpdateRecipeCommandHandler : IRequestHandler<UpdateRecipeCommand, RecipeDto>
{
    private readonly IRecipeRepository _recipeRepository;
    private readonly IMapper _mapper;

    public UpdateRecipeCommandHandler(
        IRecipeRepository recipeRepository,
        IMapper mapper)
    {
        _recipeRepository = recipeRepository;
        _mapper = mapper;
    }

    public async Task<RecipeDto> Handle(UpdateRecipeCommand request, CancellationToken cancellationToken)
    {
        var existingRecipe = await _recipeRepository.GetByIdAsync(request.Id);

        if (existingRecipe == null)
        {
            throw new RecipeNotFoundException(request.Id);
        }

        existingRecipe.Name = request.Name;
        existingRecipe.Description = request.Description;
        existingRecipe.ImageUrl = request.ImageUrl;
        existingRecipe.Category = request.Category;
        existingRecipe.Cuisine = request.Cuisine;
        existingRecipe.PrepTimeMinutes = request.PrepTimeMinutes;
        existingRecipe.CookTimeMinutes = request.CookTimeMinutes;
        existingRecipe.Nutrition = new Nutrition
        {
            Calories = request.Nutrition.Calories,
            Protein = request.Nutrition.Protein,
            Fat = request.Nutrition.Fat,
            Carbs = request.Nutrition.Carbs
        };
        existingRecipe.Ingredients = request.Ingredients.Select(i => new Ingredient
        {
            Name = i.Name,
            Amount = i.Amount,
            Unit = i.Unit
        }).ToList();
        existingRecipe.Instructions = request.Instructions;
        existingRecipe.UpdatedAt = DateTime.UtcNow;

        await _recipeRepository.UpdateAsync(existingRecipe);

        return _mapper.Map<RecipeDto>(existingRecipe);
    }
}