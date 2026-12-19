namespace CleanCatalog.Application.Products;

public sealed record ListProducts;

public sealed record FindProduct(int Id);

internal sealed class ListProductsHandler(ICatalogReader reader) : IHandler<ListProducts, IReadOnlyList<ProductDto>>
{
    public Task<IReadOnlyList<ProductDto>> HandleAsync(ListProducts request, CancellationToken cancellationToken) =>
        reader.ListProductsAsync(cancellationToken);
}

internal sealed class FindProductHandler(ICatalogReader reader) : IHandler<FindProduct, ProductDto?>
{
    public Task<ProductDto?> HandleAsync(FindProduct request, CancellationToken cancellationToken) =>
        reader.FindProductAsync(request.Id, cancellationToken);
}
