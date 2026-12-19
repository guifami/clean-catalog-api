using CleanCatalog.Application;
using CleanCatalog.Domain;
using CleanCatalog.Infrastructure.Accounts;
using CleanCatalog.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CleanCatalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Catalog")
            ?? throw new InvalidOperationException("The connection string 'Catalog' is missing");
        services
            .AddDbContext<CatalogContext>(options => options.UseSqlServer(connectionString))
            .AddScoped(typeof(IRepository<>), typeof(Repository<>))
            .AddScoped<ICatalogReader, CatalogReader>()
            .AddScoped<AccountSeeder>();
        services.AddHealthChecks().AddDbContextCheck<CatalogContext>();
        return services;
    }

    /// <summary>The same rules for the website and for the API.</summary>
    public static IdentityBuilder AddCatalogStores(this IdentityBuilder identity)
    {
        identity.Services.Configure<IdentityOptions>(options => options.Password.RequiredLength = 10);
        return identity
            .AddEntityFrameworkStores<CatalogContext>()
            .AddErrorDescriber<PortugueseIdentityErrors>();
    }

    /// <summary>Creates or updates the tables, and creates the administrator of the settings.</summary>
    public static async Task InitializeCatalogAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        await scope.ServiceProvider.GetRequiredService<CatalogContext>().Database.MigrateAsync();
        await scope.ServiceProvider.GetRequiredService<AccountSeeder>().SeedAsync();
    }
}
