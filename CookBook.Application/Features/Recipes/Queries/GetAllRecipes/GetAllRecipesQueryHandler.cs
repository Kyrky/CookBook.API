using System.Linq.Expressions;
using MediatR;
using CookBook.Application.Features.Common;
using CookBook.Application.Common.Extensions;
using CookBook.Contracts.Features.Recipes;
using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces.Repositories;
using AutoMapper;

namespace CookBook.Application.Features.Recipes.Queries.GetAllRecipes;

public class GetAllRecipesQueryHandler : IRequestHandler<GetAllRecipesQuery, PagedResult<RecipeDto>>
{
    private readonly IRecipeRepository _recipeRepository;
    private readonly IMapper _mapper;

    public GetAllRecipesQueryHandler(
        IRecipeRepository recipeRepository,
        IMapper mapper)
    {
        _recipeRepository = recipeRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<RecipeDto>> Handle(GetAllRecipesQuery request, CancellationToken cancellationToken)
    {
        Expression<Func<Recipe, bool>> filter = r => true;

        if (!string.IsNullOrEmpty(request.Category))
        {
            filter = ExpressionExtensions.And(filter, r => r.Category == request.Category);
        }

        if (!string.IsNullOrEmpty(request.Cuisine))
        {
            filter = ExpressionExtensions.And(filter, r => r.Cuisine == request.Cuisine);
        }

        if (!string.IsNullOrEmpty(request.SearchTerm))
        {
            filter = ExpressionExtensions.And(filter, r => r.Name.Contains(request.SearchTerm) || r.Description.Contains(request.SearchTerm));
        }

        var (recipes, totalCount) = await _recipeRepository.GetPagedAsync(
            filter,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        var recipeDtos = _mapper.Map<IEnumerable<RecipeDto>>(recipes);

        return new PagedResult<RecipeDto>
        {
            Items = recipeDtos,
            TotalItems = (int)totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}