using CookBook.Infrastructure.Persistence.MongoDB;
using CookBook.Infrastructure.Persistence.MongoDB.Repositories;
using CookBook.Domain.Interfaces.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace CookBook.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        try
        {
            BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));
        }
        catch (BsonSerializationException)
        {
    
        }

        services.Configure<MongoDbSettings>(configuration.GetSection("MongoDbSettings"));
        services.Configure<Authentication.JwtSettings>(configuration.GetSection("JwtSettings"));

        services.AddSingleton<MongoDbContext>();
        services.AddSingleton<CookBook.Application.Services.Interfaces.IJwtTokenGenerator, Authentication.JwtTokenGenerator>();

        services.AddScoped<IRecipeRepository, RecipeRepository>();
        services.AddScoped<IMealPlanRepository, MealPlanRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();
        services.AddScoped<ICollectionRepository, CollectionRepository>();

        return services;
    }
}