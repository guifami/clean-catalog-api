using CleanCatalog.Api.Controllers;
using CleanCatalog.Tests;
using CleanCatalog.Web.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.MsSql;

[assembly: AssemblyFixture(typeof(Servers))]

namespace CleanCatalog.Tests;

/// <summary>The API and the website, both with the same real SQL Server. Every test class shares them.</summary>
public sealed class Servers : IAsyncLifetime
{
    public const string AdminEmail = "admin@example.com";
    public const string Password = "Right-password-1";

    private readonly MsSqlContainer _database =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    public WebApplicationFactory<TokenController> Api { get; private set; } = null!;

    public WebApplicationFactory<HomeController> Web { get; private set; } = null!;

    /// <summary>Also starts both programs, so the tables are ready before the first test.</summary>
    public async ValueTask InitializeAsync()
    {
        await _database.StartAsync();
        Api = new WebApplicationFactory<TokenController>().WithWebHostBuilder(Configure);
        _ = Api.Server;
        Web = new WebApplicationFactory<HomeController>().WithWebHostBuilder(Configure);
        _ = Web.Server;
    }

    public async ValueTask DisposeAsync()
    {
        await Api.DisposeAsync();
        await Web.DisposeAsync();
        await _database.DisposeAsync();
    }

    private void Configure(IWebHostBuilder builder) => builder
        .UseSetting("ConnectionStrings:Catalog", _database.GetConnectionString())
        .UseSetting("Admin:Email", AdminEmail)
        .UseSetting("Admin:Password", Password);
}
