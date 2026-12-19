using CleanCatalog.Application;
using CleanCatalog.Application.Categories;
using CleanCatalog.Application.Products;
using CleanCatalog.Infrastructure.Accounts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CleanCatalog.Web.Controllers;

[Authorize]
public sealed class ProductsController(
    IHandler<FindProduct, ProductDto?> find,
    IHandler<ListCategories, IReadOnlyList<CategoryDto>> listCategories) : CatalogController
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Index(
        [FromServices] IHandler<ListProducts, IReadOnlyList<ProductDto>> handler,
        CancellationToken cancellationToken) =>
        View(await handler.HandleAsync(new ListProducts(), cancellationToken));

    [HttpGet]
    [AllowAnonymous]
    public Task<IActionResult> Details(int id, CancellationToken cancellationToken) => ShowAsync(id, cancellationToken);

    [HttpGet]
    public Task<IActionResult> Create(CancellationToken cancellationToken) =>
        FormAsync(new ProductInput(), cancellationToken);

    [HttpPost]
    public async Task<IActionResult> Create(
        ProductInput input,
        [FromServices] IHandler<CreateProduct, int> handler,
        CancellationToken cancellationToken) =>
        await TryAsync(() => handler.HandleAsync(new CreateProduct(input), cancellationToken))
            ? RedirectToAction(nameof(Index))
            : await FormAsync(input, cancellationToken);

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken) =>
        await find.HandleAsync(new FindProduct(id), cancellationToken) is { } product
            ? await FormAsync(ProductInput.From(product), cancellationToken)
            : NotFound();

    [HttpPost]
    public async Task<IActionResult> Edit(
        int id,
        ProductInput input,
        [FromServices] IHandler<ChangeProduct, bool> handler,
        CancellationToken cancellationToken)
    {
        var found = false;
        return await TryAsync(async () =>
            found = await handler.HandleAsync(new ChangeProduct(id, input), cancellationToken))
            ? Finish(found)
            : await FormAsync(input, cancellationToken);
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public Task<IActionResult> Delete(int id, CancellationToken cancellationToken) => ShowAsync(id, cancellationToken);

    [HttpPost]
    [ActionName(nameof(Delete))]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(
        int id, [FromServices] IHandler<RemoveProduct, bool> handler, CancellationToken cancellationToken) =>
        Finish(await handler.HandleAsync(new RemoveProduct(id), cancellationToken));

    private async Task<IActionResult> ShowAsync(int id, CancellationToken cancellationToken) =>
        await find.HandleAsync(new FindProduct(id), cancellationToken) is { } product ? View(product) : NotFound();

    private async Task<IActionResult> FormAsync(ProductInput input, CancellationToken cancellationToken)
    {
        ViewBag.Categories = new SelectList(
            await listCategories.HandleAsync(new ListCategories(), cancellationToken),
            nameof(CategoryDto.Id),
            nameof(CategoryDto.Name));
        return View(input);
    }

    private IActionResult Finish(bool found) => found ? RedirectToAction(nameof(Index)) : NotFound();
}
