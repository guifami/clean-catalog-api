using CleanCatalog.Application.Categories;
using CleanCatalog.Application.Products;

namespace CleanCatalog.Application;

/// <summary>The reading side: goes straight from the tables to what the screens show.</summary>
public interface ICatalogReader
{
    Task<IReadOnlyList<CategoryDto>> ListCategoriesAsync(CancellationToken cancellationToken);

    Task<CategoryDto?> FindCategoryAsync(int id, CancellationToken cancellationToken);

    Task<bool> HasProductsAsync(int categoryId, CancellationToken cancellationToken);

    Task<IReadOnlyList<ProductDto>> ListProductsAsync(CancellationToken cancellationToken);

    Task<ProductDto?> FindProductAsync(int id, CancellationToken cancellationToken);
}
