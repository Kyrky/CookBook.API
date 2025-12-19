using AutoMapper;
using CookBook.Contracts.Features.Recipes;
using CookBook.Domain.Entities;
using CookBook.Domain.ValueObjects;

namespace CookBook.Application.Features.Common.Mappings;

public class RecipeMappingProfile : Profile
{
    public RecipeMappingProfile()
    {
        CreateMap<Recipe, RecipeDto>()
            .ReverseMap();

        CreateMap<Nutrition, NutritionDto>()
            .ReverseMap();

        CreateMap<Ingredient, IngredientDto>()
            .ReverseMap();
    }
}