using MediatR;
using CookBook.Contracts.Features.Recipes;
using CookBook.Domain.Entities;
using CookBook.Domain.Exceptions;
using CookBook.Domain.Interfaces;
using CookBook.Domain.Interfaces.Repositories;
using AutoMapper;

namespace CookBook.Application.Features.Recipes.Queries.GetRecipeById;

public class GetRecipeByIdQueryHandler : IRequestHandler<GetRecipeByIdQuery, RecipeDto>
{
    private readonly IRecipeRepository _recipeRepository;
    private readonly IMapper _mapper;

    public GetRecipeByIdQueryHandler(
        IRecipeRepository recipeRepository,
        IMapper mapper)
    {
        _recipeRepository = recipeRepository;
        _mapper = mapper;
    }

    public async Task<RecipeDto> Handle(GetRecipeByIdQuery request, CancellationToken cancellationToken)
    {
        var recipe = await _recipeRepository.GetByIdAsync(request.Id);

        if (recipe == null)
        {
            throw new RecipeNotFoundException(request.Id);
        }

        return _mapper.Map<RecipeDto>(recipe);
    }
}