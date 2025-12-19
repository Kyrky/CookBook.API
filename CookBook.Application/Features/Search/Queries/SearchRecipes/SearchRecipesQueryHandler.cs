using MediatR;
using CookBook.Application.Features.Common;
using CookBook.Application.Features.Common.Interfaces;
using CookBook.Contracts.Features.Search;
using CookBook.Contracts.Features.Recipes;
using CookBook.Domain.Interfaces;
using CookBook.Domain.Interfaces.Repositories;
using AutoMapper;

namespace CookBook.Application.Features.Search.Queries.SearchRecipes;

public class SearchRecipesQueryHandler : IRequestHandler<SearchRecipesQuery, PagedResult<RecipeDto>>
{
    private readonly ISearchService _searchService;
    private readonly IRecipeRepository _recipeRepository;
    private readonly IMapper _mapper;

    public SearchRecipesQueryHandler(
        ISearchService searchService,
        IRecipeRepository recipeRepository,
        IMapper mapper)
    {
        _searchService = searchService;
        _recipeRepository = recipeRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<RecipeDto>> Handle(SearchRecipesQuery request, CancellationToken cancellationToken)
    {
        var searchResults = await _searchService.SearchRecipesAsync(
            request.Query,
            request.Category,
            request.Cuisine,
            request.MaxPrepTime,
            request.MaxCookTime,
            request.PageNumber,
            request.PageSize,
            cancellationToken);

        var recipeDtos = _mapper.Map<IEnumerable<RecipeDto>>(searchResults.Results);

        return new PagedResult<RecipeDto>
        {
            Items = recipeDtos,
            TotalItems = searchResults.TotalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}