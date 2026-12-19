using CleanCatalog.Application;
using CleanCatalog.Application.Products;
using Microsoft.AspNetCore.Mvc;

namespace CleanCatalog.Web.Controllers;

public sealed class HomeController : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromServices] IHandler<ListProducts, IReadOnlyList<ProductDto>> handler,
        CancellationToken cancellationToken) =>
        View(await handler.HandleAsync(new ListProducts(), cancellationToken));

    [HttpGet]
    public IActionResult Privacy() => View();

    /// <summary>Also answers for forms that failed, so it accepts every method and needs no form token.</summary>
    [IgnoreAntiforgeryToken]
    public IActionResult Error(int? code) => View(code);
}
