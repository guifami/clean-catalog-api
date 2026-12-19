using CleanCatalog.Application;
using CleanCatalog.Application.Products;
using CleanCatalog.Infrastructure.Accounts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanCatalog.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public sealed class ProductsController : ControllerBase
{
    /// <summary>Lista os produtos</summary>
    [HttpGet]
    public Task<IReadOnlyList<ProductDto>> List(
        [FromServices] IHandler<ListProducts, IReadOnlyList<ProductDto>> handler,
        CancellationToken cancellationToken) =>
        handler.HandleAsync(new ListProducts(), cancellationToken);

    /// <summary>Mostra um produto</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> Find(
        int id, [FromServices] IHandler<FindProduct, ProductDto?> handler, CancellationToken cancellationToken) =>
        await handler.HandleAsync(new FindProduct(id), cancellationToken) is { } product ? product : NotFound();

    /// <summary>Cria um produto</summary>
    [HttpPost]
    [ProducesResponseType<ProductDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        ProductInput input,
        [FromServices] IHandler<CreateProduct, int> create,
        [FromServices] IHandler<FindProduct, ProductDto?> find,
        CancellationToken cancellationToken)
    {
        var id = await create.HandleAsync(new CreateProduct(input), cancellationToken);
        return CreatedAtAction(
            nameof(Find), new { id }, await find.HandleAsync(new FindProduct(id), cancellationToken));
    }

    /// <summary>Muda todos os dados de um produto</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Change(
        int id,
        ProductInput input,
        [FromServices] IHandler<ChangeProduct, bool> handler,
        CancellationToken cancellationToken) =>
        await handler.HandleAsync(new ChangeProduct(id, input), cancellationToken) ? NoContent() : NotFound();

    /// <summary>Apaga um produto, só para administradores</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(
        int id, [FromServices] IHandler<RemoveProduct, bool> handler, CancellationToken cancellationToken) =>
        await handler.HandleAsync(new RemoveProduct(id), cancellationToken) ? NoContent() : NotFound();
}
