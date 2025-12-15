using CookBook.Infrastructure.Persistence.MongoDB;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CookBook.Tests;

public class IntegrationTestBase : IClassFixture<IntegrationTestWebAppFactory>
{
    protected readonly HttpClient Client;
    protected readonly MongoDbContext DbContext;
    private readonly IntegrationTestWebAppFactory _factory;

    public IntegrationTestBase(IntegrationTestWebAppFactory factory)
    {
        _factory = factory;
        Client = factory.CreateClient();
        
        // Получаем доступ к базе данных для проверок
        var scope = factory.Services.CreateScope();
        DbContext = scope.ServiceProvider.GetRequiredService<MongoDbContext>();
    }
    
    // Здесь можно добавить методы для очистки базы, если нужно.
    // Но для простоты пока оставим как есть (база живет пока живет factory).
}
