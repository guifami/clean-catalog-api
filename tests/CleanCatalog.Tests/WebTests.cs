using CleanCatalog.Application;
using CleanCatalog.Web.Controllers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace CleanCatalog.Tests;

public sealed class WebTests(Servers servers)
{
    private readonly Browser _browser = new(servers.Web);

    [Fact]
    public async Task Everybody_can_see_the_products()
    {
        await _browser.OpenAsync("/");
        Sees("Na vitrine");
        Sees("R$ 7,45");

        await _browser.OpenAsync("/Products/Details/1");
        Sees("Caderno espiral 100 folhas");
        Sees("50 em estoque");
        Sees("/images/caderno.svg");
        DoesNotSee(">Apagar<");
    }

    [Fact]
    public async Task The_login_goes_back_to_the_page_that_asked_for_it()
    {
        await _browser.LogInAsync(Servers.AdminEmail, page: "/Categories");

        Assert.Equal("/Categories", _browser.Path);
        Sees("Material Escolar");
        Sees(Servers.AdminEmail);
    }

    [Fact]
    public async Task The_login_never_goes_to_another_site()
    {
        await _browser.LogInAsync(Servers.AdminEmail, page: "/Account/Login?returnUrl=https://example.org/");

        Assert.Equal("/", _browser.Path);
        Sees("Sair");
    }

    [Fact]
    public async Task Whoever_leaves_has_to_log_in_again()
    {
        await _browser.LogInAsync(Servers.AdminEmail);

        await _browser.SubmitAsync();
        await _browser.OpenAsync("/Categories");

        Assert.StartsWith("/Account/Login", _browser.Path, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Five_wrong_passwords_close_the_account_for_a_while()
    {
        await RegisterAsync("locked@example.com");
        var other = new Browser(servers.Web);
        for (var attempt = 0; attempt < 5; attempt++)
        {
            await other.LogInAsync("locked@example.com", "Wrong-password-1");
        }

        await other.LogInAsync("locked@example.com");

        Assert.Contains("espere cinco minutos", other.Page, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_incomplete_login_stays_on_the_form()
    {
        await _browser.LogInAsync("not an email", string.Empty);

        Sees("O e-mail é inválido.");
        Sees("A senha é obrigatória.");
    }

    [Fact]
    public async Task The_registration_explains_what_is_wrong()
    {
        await _browser.OpenAsync("/Account/Register");

        await _browser.SubmitAsync(("Email", "new@example.com"), ("Password", "a"), ("ConfirmPassword", "b"));
        Sees("As senhas são diferentes.");

        await _browser.SubmitAsync(("Email", "new user@example.com"), ("Password", "a"), ("ConfirmPassword", "a"));
        Sees("A senha deve ter um símbolo.");

        await _browser.SubmitAsync(
            ("Email", "joão@example.com"), ("Password", Servers.Password), ("ConfirmPassword", Servers.Password));
        Sees("O e-mail tem caracteres que não são aceitos.");
    }

    [Fact]
    public async Task A_visitor_registers_and_works_but_cannot_remove()
    {
        await RegisterAsync("visitor@example.com");
        Sees("visitor@example.com");

        await _browser.OpenAsync("/Products/Details/2");
        DoesNotSee(">Apagar<");
        await _browser.OpenAsync("/Categories");
        DoesNotSee(">Apagar<");
        await _browser.OpenAsync("/Products/Delete/2");
        Assert.Equal(HttpStatusCode.Forbidden, _browser.Status);
        Sees("Só para administradores");
    }

    [Fact]
    public async Task A_category_is_created_renamed_and_removed()
    {
        await _browser.LogInAsync(Servers.AdminEmail, page: "/Categories/Create");

        await _browser.SubmitAsync(("Name", "Ar"));
        Sees("O nome deve ter de 3 a 100 caracteres.");
        await _browser.SubmitAsync(("Name", "Arte"));
        Assert.Equal("/Categories", _browser.Path);

        var id = _browser.IdOf("Arte");
        await _browser.OpenAsync($"/Categories/Edit/{id}");
        await _browser.SubmitAsync(("Name", string.Empty));
        Sees("O nome é obrigatório.");
        await _browser.SubmitAsync(("Name", "Pintura"));
        await _browser.OpenAsync($"/Categories/Details/{id}");
        Sees("<h1>Pintura</h1>");

        await _browser.OpenAsync($"/Categories/Delete/{id}");
        await _browser.SubmitAsync();
        Assert.Equal("/Categories", _browser.Path);
        DoesNotSee("Pintura");
    }

    [Fact]
    public async Task A_category_with_products_stays()
    {
        await _browser.LogInAsync(Servers.AdminEmail, page: "/Categories/Delete/1");

        await _browser.SubmitAsync();

        Sees("A categoria ainda tem produtos.");
    }

    [Fact]
    public async Task A_product_is_created_changed_and_removed()
    {
        await _browser.LogInAsync(Servers.AdminEmail, page: "/Products/Create");

        await _browser.SubmitAsync(("Name", "Giz"), ("Description", "Giz branco"), ("Price", "abc"), ("CategoryId", "1"));
        Sees("\"abc\" não serve para Preço.");
        await _browser.SubmitAsync(("Name", "Giz"), ("Price", string.Empty), ("CategoryId", "1"));
        Sees("Preencha este campo.");
        await _browser.SubmitAsync(("Name", "Giz"), ("Price", "1234.50"), ("Stock", "0"), ("CategoryId", "999"));
        Sees("Escolha uma categoria que exista.");
        await _browser.SubmitAsync(("CategoryId", "3"));
        Assert.Equal("/Products", _browser.Path);

        var id = _browser.IdOf("Giz");
        await _browser.OpenAsync($"/Products/Details/{id}");
        Sees("R$ 1.234,50");
        Sees("Sem estoque");
        Sees("/images/noimage.svg");

        // Saving without touching anything keeps everything, also the price.
        await _browser.OpenAsync($"/Products/Edit/{id}");
        await _browser.SubmitAsync(("Name", "Giz de cera"), ("Image", "../css/site.css"));
        await _browser.OpenAsync($"/Products/Details/{id}");
        Sees("<h1>Giz de cera</h1>");
        Sees("Acessórios");
        Sees("R$ 1.234,50");
        Sees("/images/noimage.svg");

        await _browser.OpenAsync($"/Products/Edit/{id}");
        await _browser.SubmitAsync(("Description", "Giz"));
        Sees("A descrição deve ter de 5 a 200 caracteres.");

        await _browser.OpenAsync($"/Products/Delete/{id}");
        await _browser.SubmitAsync();
        Assert.Equal("/Products", _browser.Path);
        DoesNotSee("Giz de cera");
    }

    [Theory]
    [InlineData("/Categories/Details/999")]
    [InlineData("/Categories/Edit/999")]
    [InlineData("/Categories/Delete/999")]
    [InlineData("/Products/Details/999")]
    [InlineData("/Products/Edit/999")]
    [InlineData("/Products/Delete/999")]
    [InlineData("/nowhere")]
    public async Task A_page_that_does_not_exist_says_so(string path)
    {
        await _browser.LogInAsync(Servers.AdminEmail);

        await _browser.OpenAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, _browser.Status);
        Sees("Não encontramos esta página");
    }

    [Theory]
    [InlineData("Categories")]
    [InlineData("Products")]
    public async Task What_somebody_else_removed_cannot_change(string path)
    {
        await _browser.LogInAsync(Servers.AdminEmail, page: $"/{path}/Create");
        await _browser.SubmitAsync(("Name", "Cola"), ("Description", "Cola branca"), ("CategoryId", "3"));
        var id = _browser.IdOf("Cola");
        var other = new Browser(servers.Web);
        await other.LogInAsync(Servers.AdminEmail, page: $"/{path}/Edit/{id}");

        await _browser.OpenAsync($"/{path}/Delete/{id}");
        await _browser.SubmitAsync();
        await other.SubmitAsync();

        Assert.Equal(HttpStatusCode.NotFound, other.Status);
    }

    [Fact]
    public async Task A_form_sent_from_another_site_is_refused()
    {
        await _browser.LogInAsync(Servers.AdminEmail);

        await _browser.PostWithoutTokenAsync("/Categories/Delete/3");

        Assert.Equal(HttpStatusCode.BadRequest, _browser.Status);
        Sees("Algo deu errado");
    }

    [Fact]
    public async Task A_failure_shows_a_friendly_page()
    {
        WebApplicationFactory<HomeController> broken = servers.Web.WithWebHostBuilder(builder =>
            builder.ConfigureTestServices(services => services.AddScoped<ICatalogReader>(
                _ => throw new InvalidOperationException("secret detail"))));
        var browser = new Browser(broken);

        await browser.OpenAsync("/Products");

        Assert.Equal(HttpStatusCode.InternalServerError, browser.Status);
        Assert.Contains("Algo deu errado", browser.Page, StringComparison.Ordinal);
        Assert.DoesNotContain("secret detail", browser.Page, StringComparison.Ordinal);
    }

    [Fact]
    public void The_website_does_not_start_without_its_settings()
    {
        var empty = new WebApplicationFactory<HomeController>()
            .WithWebHostBuilder(builder => builder.UseEnvironment("Production"));

        var error = Assert.Throws<InvalidOperationException>(() => empty.Server);

        Assert.Contains("Catalog", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("/health")]
    [InlineData("/Home/Privacy")]
    public async Task Public_pages_open_without_a_login(string path)
    {
        await _browser.OpenAsync(path);

        Assert.Equal((HttpStatusCode.OK, path), (_browser.Status, _browser.Path));
    }

    private async Task RegisterAsync(string email)
    {
        await _browser.OpenAsync("/Account/Register");
        await _browser.SubmitAsync(
            ("Email", email), ("Password", Servers.Password), ("ConfirmPassword", Servers.Password));
    }

    private void Sees(string text) => Assert.Contains(text, _browser.Page, StringComparison.Ordinal);

    private void DoesNotSee(string text) => Assert.DoesNotContain(text, _browser.Page, StringComparison.Ordinal);
}
