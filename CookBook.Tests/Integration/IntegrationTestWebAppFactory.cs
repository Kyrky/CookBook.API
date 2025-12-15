using CookBook.Infrastructure;
using CookBook.Infrastructure.Persistence.MongoDB;
using CookBook.Infrastructure.Persistence.MongoDB.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Testcontainers.MongoDb;
using Xunit;

namespace CookBook.Tests;

public class IntegrationTestWebAppFactory : WebApplicationFactory<CookBook.API.Program>, IAsyncLifetime
{
    private readonly MongoDbContainer _dbContainer = new MongoDbBuilder()
        .WithImage("mongo:latest")
        .WithLabel("com.docker.compose.project", "temp")
        .WithLabel("com.docker.compose.service", "mongo-test")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureTestServices(services =>
        {
            // Удаляем старую настройку MongoDbSettings
            services.RemoveAll(typeof(IConfigureOptions<MongoDbSettings>));
            services.RemoveAll(typeof(IOptions<MongoDbSettings>));

            // Регистрируем новую настройку, которая смотрит на контейнер
            services.Configure<MongoDbSettings>(options =>
            {
                options.ConnectionString = _dbContainer.GetConnectionString();
                options.DatabaseName = "cookbook_tests";
            });

            // Re-register DbContext to ensure it picks up the new settings if it was singleton
            // In our case it is Singleton, so we might need to remove and add it again or just scope it?
            // Existing is services.AddSingleton<MongoDbContext>();
            services.RemoveAll(typeof(MongoDbContext));
            services.AddSingleton<MongoDbContext>();
        });
    }

    public Task InitializeAsync()
    {
        return _dbContainer.StartAsync();
    }

    public new Task DisposeAsync()
    {
        return _dbContainer.StopAsync();
    }
}
