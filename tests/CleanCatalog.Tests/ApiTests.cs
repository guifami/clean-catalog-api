using System.Net.Http.Headers;
using CleanCatalog.Api.Tokens;
using CleanCatalog.Application;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace CleanCatalog.Tests;

public sealed class ApiTests(Servers servers)
{
    private static CancellationToken Cancel => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("/api/categories")]
    [InlineData("/api/products")]
    public async Task The_catalog_needs_a_token(string path)
    {
        var response = await servers.Api.CreateClient().GetAsync(path, Cancel);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("somebody@example.com", "Wrong-password-1")]
    [InlineData("nobody@example.com", Servers.Password)]
    public async Task A_wrong_login_never_says_what_was_wrong(string email, string password)
    {
        var admin = await LogInAsync(Servers.AdminEmail);
        await admin.PostAsJsonAsync(
            "/api/token/createuser", new { email = "somebody@example.com", password = Servers.Password }, Cancel);

        var response = await servers.Api.CreateClient()
            .PostAsJsonAsync("/api/token/loginuser", new { email, password }, Cancel);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("E-mail ou senha incorretos.", (string?)(await ReadAsync(response))["detail"]);
    }

    [Fact]
    public async Task The_token_lasts_ten_minutes()
    {
        var response = await servers.Api.CreateClient().PostAsJsonAsync(
            "/api/token/loginuser", new { email = Servers.AdminEmail, password = Servers.Password }, Cancel);

        var expiration = (DateTimeOffset)(await ReadAsync(response))["expiration"]!;
        Assert.InRange(expiration - DateTimeOffset.UtcNow, TimeSpan.FromMinutes(9), TimeSpan.FromMinutes(10));
    }

    [Fact]
    public async Task The_first_products_are_there_in_alphabetical_order()
    {
        var client = await LogInAsync(Servers.AdminEmail);

        var products = (await client.GetFromJsonAsync<JsonArray>("/api/products", Cancel))!;

        var names = products.Select(product => (string)product!["name"]!).ToList();
        Assert.Equal(names.Order(StringComparer.Ordinal), names);
        var notebook = products.Single(product => (string)product!["name"]! == "Caderno espiral")!;
        Assert.Equal((7.45m, "Material Escolar"), ((decimal)notebook["price"]!, (string)notebook["categoryName"]!));
    }

    [Fact]
    public async Task A_category_is_created_renamed_and_removed()
    {
        var client = await LogInAsync(Servers.AdminEmail);

        var created = await client.PostAsJsonAsync("/api/categories", new { name = "Papel" }, Cancel);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var location = created.Headers.Location!;
        Assert.Equal("Papel", (string?)(await client.GetFromJsonAsync<JsonObject>(location, Cancel))!["name"]);

        var renamed = await client.PutAsJsonAsync(location, new { name = "Papéis" }, Cancel);
        Assert.Equal(HttpStatusCode.NoContent, renamed.StatusCode);
        var categories = (await client.GetFromJsonAsync<JsonArray>("/api/categories", Cancel))!;
        Assert.Contains(categories, category => (string)category!["name"]! == "Papéis");

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(location, Cancel)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(location, Cancel)).StatusCode);
    }

    [Fact]
    public async Task A_product_is_created_changed_and_removed()
    {
        var client = await LogInAsync(Servers.AdminEmail);

        var created = await client.PostAsJsonAsync("/api/products", Product("Caneta"), Cancel);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("Acessórios", (string?)(await ReadAsync(created))["categoryName"]);
        var location = created.Headers.Location!;

        var changed = await client.PutAsJsonAsync(location, Product("Caneta azul", categoryId: 1), Cancel);
        Assert.Equal(HttpStatusCode.NoContent, changed.StatusCode);
        var product = (await client.GetFromJsonAsync<JsonObject>(location, Cancel))!;
        Assert.Equal(
            ("Caneta azul", "Material Escolar"), ((string)product["name"]!, (string)product["categoryName"]!));

        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync(location, Cancel)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(location, Cancel)).StatusCode);
    }

    [Theory]
    [InlineData("/api/categories/999")]
    [InlineData("/api/products/999")]
    public async Task What_does_not_exist_cannot_change(string path)
    {
        var client = await LogInAsync(Servers.AdminEmail);

        Assert.Equal(
            HttpStatusCode.NotFound, (await client.PutAsJsonAsync(path, Product("Caneta"), Cancel)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.DeleteAsync(path, Cancel)).StatusCode);
    }

    [Fact]
    public async Task Every_wrong_field_is_explained_at_once()
    {
        var client = await LogInAsync(Servers.AdminEmail);

        var response = await client.PostAsJsonAsync(
            "/api/products",
            new { name = "Ca", description = "Azul", price = -1, stock = 10000, image = new string('x', 251) },
            Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(
            [
                "A descrição deve ter de 5 a 200 caracteres.",
                "O nome da imagem deve ter no máximo 250 caracteres.",
                "O nome deve ter de 3 a 100 caracteres.",
                "O preço deve ser de 0 a 99.999.999,99.",
                "O estoque deve ser de 0 a 9999.",
            ],
            await ErrorsAsync(response));
    }

    [Fact]
    public async Task A_product_needs_a_category_that_exists()
    {
        var client = await LogInAsync(Servers.AdminEmail);

        var response = await client.PostAsJsonAsync("/api/products", Product("Caneta", categoryId: 999), Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["Escolha uma categoria que exista."], await ErrorsAsync(response));
    }

    [Fact]
    public async Task A_category_with_products_stays()
    {
        var client = await LogInAsync(Servers.AdminEmail);

        var response = await client.DeleteAsync("/api/categories/1", Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(["A categoria ainda tem produtos."], await ErrorsAsync(response));
    }

    [Fact]
    public async Task A_new_user_can_do_everything_except_remove()
    {
        var admin = await LogInAsync(Servers.AdminEmail);
        var user = new { email = "user@example.com", password = Servers.Password };
        Assert.Equal(
            HttpStatusCode.NoContent,
            (await admin.PostAsJsonAsync("/api/token/createuser", user, Cancel)).StatusCode);

        var client = await LogInAsync(user.email);

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/api/products/1", Cancel)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.DeleteAsync("/api/products/1", Cancel)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.DeleteAsync("/api/categories/1", Cancel)).StatusCode);
    }

    [Fact]
    public async Task A_user_needs_a_new_email_and_a_strong_password()
    {
        var client = await LogInAsync(Servers.AdminEmail);

        var weak = await client.PostAsJsonAsync(
            "/api/token/createuser", new { email = "weak@example.com", password = "." }, Cancel);
        var repeated = await client.PostAsJsonAsync(
            "/api/token/createuser", new { email = Servers.AdminEmail, password = Servers.Password }, Cancel);

        Assert.Equal(HttpStatusCode.BadRequest, weak.StatusCode);
        Assert.Equal(
            [
                "A senha deve ter um número.",
                "A senha deve ter uma letra minúscula.",
                "A senha deve ter uma letra maiúscula.",
                "A senha deve ter no mínimo 10 caracteres.",
            ],
            await ErrorsAsync(weak));
        Assert.Equal(["Este e-mail já está cadastrado."], await ErrorsAsync(repeated));
    }

    [Fact]
    public async Task A_failure_does_not_show_details()
    {
        var broken = servers.Api.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddScoped<ICatalogReader>(_ => throw new InvalidOperationException("secret detail"))));
        var client = await LogInAsync(Servers.AdminEmail);
        var brokenClient = broken.CreateClient();
        brokenClient.DefaultRequestHeaders.Authorization = client.DefaultRequestHeaders.Authorization;

        var response = await brokenClient.GetAsync("/api/products", Cancel);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.DoesNotContain("secret detail", await response.Content.ReadAsStringAsync(Cancel), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/health")]
    [InlineData("/")]
    [InlineData("/swagger/v1/swagger.json")]
    public async Task Public_pages_open_without_a_token(string path) =>
        Assert.Equal(HttpStatusCode.OK, (await servers.Api.CreateClient().GetAsync(path, Cancel)).StatusCode);

    [Fact]
    public void A_short_secret_is_refused() =>
        Assert.Throws<ArgumentException>(() => new JwtSettings("short"));

    [Fact]
    public void The_api_does_not_start_without_its_settings()
    {
        var empty = servers.Api.WithWebHostBuilder(builder => builder.UseEnvironment("Production"));

        var error = Assert.Throws<InvalidOperationException>(() => empty.Server);

        Assert.Contains("Jwt:Secret", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void The_administrator_also_needs_a_strong_password()
    {
        var weak = servers.Api.WithWebHostBuilder(builder => builder
            .UseSetting("Admin:Email", "other@example.com")
            .UseSetting("Admin:Password", "weak"));

        var error = Assert.Throws<InvalidOperationException>(() => weak.Server);

        Assert.Contains("A senha deve ter no mínimo 10 caracteres.", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("incomplete@example.com", "")]
    public async Task The_api_also_starts_without_an_administrator(string email, string password)
    {
        var client = servers.Api.WithWebHostBuilder(builder => builder
            .UseSetting("Admin:Email", email)
            .UseSetting("Admin:Password", password)).CreateClient();

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/health", Cancel)).StatusCode);
    }

    private static object Product(string name, int categoryId = 3) =>
        new { name, description = "Escreve macio", price = 2.5m, stock = 10, image = (string?)null, categoryId };

    private static async Task<JsonObject> ReadAsync(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<JsonObject>(Cancel))!;

    private static async Task<IEnumerable<string>> ErrorsAsync(HttpResponseMessage response) =>
        (await ReadAsync(response))["errors"]!.AsObject()
            .OrderBy(field => field.Key, StringComparer.Ordinal)
            .SelectMany(field => field.Value!.AsArray().Select(message => (string)message!));

    private async Task<HttpClient> LogInAsync(string email)
    {
        var client = servers.Api.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/token/loginuser", new { email, password = Servers.Password }, Cancel);
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", (string)(await ReadAsync(response))["token"]!);
        return client;
    }
}
