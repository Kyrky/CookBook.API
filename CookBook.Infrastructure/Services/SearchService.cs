using CookBook.Contracts.Features.Search;
using CookBook.Contracts.Features.Recipes;
using CookBook.Domain.Entities;
using CookBook.Domain.Interfaces;
using CookBook.Application.Features.Common.Interfaces;
using CookBook.Infrastructure.Persistence.MongoDB;
using MongoDB.Driver;
using AutoMapper;

namespace CookBook.Infrastructure.Services;

public class SearchService : ISearchService
{
    private readonly MongoDbContext _context;
    private readonly IMapper _mapper;

    public SearchService(MongoDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<SearchResultDto> SearchRecipesAsync(
        string query,
        string? category = null,
        string? cuisine = null,
        int? maxPrepTime = null,
        int? maxCookTime = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var filter = Builders<Recipe>.Filter.Empty;

        if (!string.IsNullOrWhiteSpace(query))
        {
            var searchFilter = Builders<Recipe>.Filter.Or(
                Builders<Recipe>.Filter.Regex(r => r.Name, new MongoDB.Bson.BsonRegularExpression(query, "i")),
                Builders<Recipe>.Filter.Regex(r => r.Description, new MongoDB.Bson.BsonRegularExpression(query, "i")),
                Builders<Recipe>.Filter.Regex(r => r.Category, new MongoDB.Bson.BsonRegularExpression(query, "i")),
                Builders<Recipe>.Filter.Regex(r => r.Cuisine, new MongoDB.Bson.BsonRegularExpression(query, "i"))
            );
            filter &= searchFilter;
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            filter &= Builders<Recipe>.Filter.Eq(r => r.Category, category);
        }

        if (!string.IsNullOrWhiteSpace(cuisine))
        {
            filter &= Builders<Recipe>.Filter.Eq(r => r.Cuisine, cuisine);
        }

        if (maxPrepTime.HasValue)
        {
            filter &= Builders<Recipe>.Filter.Lte(r => r.PrepTimeMinutes, maxPrepTime.Value);
        }

        if (maxCookTime.HasValue)
        {
            filter &= Builders<Recipe>.Filter.Lte(r => r.CookTimeMinutes, maxCookTime.Value);
        }

        var totalCount = await _context.Recipes.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

        var skip = (pageNumber - 1) * pageSize;

        var recipes = await _context.Recipes
            .Find(filter)
            .Skip(skip)
            .Limit(pageSize)
            .ToListAsync(cancellationToken);

        var recipeDtos = _mapper.Map<List<RecipeDto>>(recipes);

        return new SearchResultDto
        {
            Results = recipeDtos,
            TotalCount = (int)totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }
}