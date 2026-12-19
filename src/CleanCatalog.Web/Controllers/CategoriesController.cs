using CleanCatalog.Application;
using CleanCatalog.Application.Categories;
using CleanCatalog.Infrastructure.Accounts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanCatalog.Web.Controllers;

[Authorize]
public sealed class CategoriesController(IHandler<FindCategory, CategoryDto?> find) : CatalogController
{
    [HttpGet]
    public async Task<IActionResult> Index(
        [FromServices] IHandler<ListCategories, IReadOnlyList<CategoryDto>> handler,
        CancellationToken cancellationToken) =>
        View(await handler.HandleAsync(new ListCategories(), cancellationToken));

    [HttpGet]
    public Task<IActionResult> Details(int id, CancellationToken cancellationToken) => ShowAsync(id, cancellationToken);

    [HttpGet]
    public IActionResult Create() => View(new CategoryInput());

    [HttpPost]
    public async Task<IActionResult> Create(
        CategoryInput input,
        [FromServices] IHandler<CreateCategory, int> handler,
        CancellationToken cancellationToken) =>
        await TryAsync(() => handler.HandleAsync(new CreateCategory(input), cancellationToken))
            ? RedirectToAction(nameof(Index))
            : View(input);

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken) =>
        await find.HandleAsync(new FindCategory(id), cancellationToken) is { } category
            ? View(new CategoryInput { Name = category.Name })
            : NotFound();

    [HttpPost]
    public async Task<IActionResult> Edit(
        int id,
        CategoryInput input,
        [FromServices] IHandler<RenameCategory, bool> handler,
        CancellationToken cancellationToken)
    {
        var found = false;
        return await TryAsync(async () =>
            found = await handler.HandleAsync(new RenameCategory(id, input), cancellationToken))
            ? Finish(found)
            : View(input);
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public Task<IActionResult> Delete(int id, CancellationToken cancellationToken) => ShowAsync(id, cancellationToken);

    [HttpPost]
    [ActionName(nameof(Delete))]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> DeleteConfirmed(
        int id, [FromServices] IHandler<RemoveCategory, bool> handler, CancellationToken cancellationToken)
    {
        var found = false;
        return await TryAsync(async () =>
            found = await handler.HandleAsync(new RemoveCategory(id), cancellationToken))
            ? Finish(found)
            : await ShowAsync(id, cancellationToken);
    }

    private async Task<IActionResult> ShowAsync(int id, CancellationToken cancellationToken) =>
        await find.HandleAsync(new FindCategory(id), cancellationToken) is { } category
            ? View(category)
            : NotFound();

    private IActionResult Finish(bool found) => found ? RedirectToAction(nameof(Index)) : NotFound();
}
