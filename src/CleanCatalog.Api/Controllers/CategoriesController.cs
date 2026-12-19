using CleanCatalog.Application;
using CleanCatalog.Application.Categories;
using CleanCatalog.Infrastructure.Accounts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanCatalog.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class CategoriesController : ControllerBase
{
    /// <summary>Lista as categorias</summary>
    [HttpGet]
    public Task<IReadOnlyList<CategoryDto>> List(
        [FromServices] IHandler<ListCategories, IReadOnlyList<CategoryDto>> handler,
        CancellationToken cancellationToken) =>
        handler.HandleAsync(new ListCategories(), cancellationToken);

    /// <summary>Mostra uma categoria</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryDto>> Find(
        int id, [FromServices] IHandler<FindCategory, CategoryDto?> handler, CancellationToken cancellationToken) =>
        await handler.HandleAsync(new FindCategory(id), cancellationToken) is { } category ? category : NotFound();

    /// <summary>Cria uma categoria</summary>
    [HttpPost]
    [ProducesResponseType<CategoryDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        CategoryInput input, [FromServices] IHandler<CreateCategory, int> handler, CancellationToken cancellationToken)
    {
        var id = await handler.HandleAsync(new CreateCategory(input), cancellationToken);
        return CreatedAtAction(nameof(Find), new { id }, new CategoryDto(id, input.Name));
    }

    /// <summary>Muda o nome de uma categoria</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Rename(
        int id,
        CategoryInput input,
        [FromServices] IHandler<RenameCategory, bool> handler,
        CancellationToken cancellationToken) =>
        await handler.HandleAsync(new RenameCategory(id, input), cancellationToken) ? NoContent() : NotFound();

    /// <summary>Apaga uma categoria sem produtos, só para administradores</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(
        int id, [FromServices] IHandler<RemoveCategory, bool> handler, CancellationToken cancellationToken) =>
        await handler.HandleAsync(new RemoveCategory(id), cancellationToken) ? NoContent() : NotFound();
}
