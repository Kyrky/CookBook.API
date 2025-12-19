using MediatR;
using CookBook.Application.Features.Common.Mappings;
using CookBook.Contracts.Features.Recipes;
using CookBook.Domain.Entities;
using CookBook.Domain.ValueObjects;
using CookBook.Domain.Interfaces.Repositories;
using AutoMapper;

namespace CookBook.Application.Features.Recipes.Commands.CreateRecipe;

public class CreateRecipeCommandHandler : IRequestHandler<CreateRecipeCommand, RecipeDto>
{
    private readonly IRecipeRepository _recipeRepository;
    private readonly IMapper _mapper;

    public CreateRecipeCommandHandler(
        IRecipeRepository recipeRepository,
        IMapper mapper)
    {
        _recipeRepository = recipeRepository;
        _mapper = mapper;
    }

    public async Task<RecipeDto> Handle(CreateRecipeCommand request, CancellationToken cancellationToken)
    {
        var recipe = new Recipe
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            Category = request.Category,
            Cuisine = request.Cuisine,
            PrepTimeMinutes = request.PrepTimeMinutes,
            CookTimeMinutes = request.CookTimeMinutes,
            Nutrition = new Nutrition
            {
                Calories = request.Nutrition.Calories,
                Protein = request.Nutrition.Protein,
                Fat = request.Nutrition.Fat,
                Carbs = request.Nutrition.Carbs
            },
            Ingredients = request.Ingredients.Select(i => new Ingredient
            {
                Name = i.Name,
                Amount = i.Amount,
                Unit = i.Unit
            }).ToList(),
            Instructions = request.Instructions,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _recipeRepository.AddAsync(recipe);

        return _mapper.Map<RecipeDto>(recipe);
    }
}