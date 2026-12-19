using System.Linq.Expressions;
using CleanCatalog.Application;
using CleanCatalog.Application.Categories;
using CleanCatalog.Application.Products;
using CleanCatalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace CleanCatalog.Infrastructure.Persistence;

internal sealed class CatalogReader(CatalogContext context) : ICatalogReader
{
    private static readonly Expression<Func<Category, CategoryDto>> ToCategory =
        category => new CategoryDto(category.Id, category.Name);

    private static readonly Expression<Func<Product, ProductDto>> ToProduct = product => new ProductDto(
        product.Id,
        product.Name,
        product.Description,
        product.Price,
        product.Stock,
        product.Image,
        product.CategoryId,
        product.Category!.Name);

    public async Task<IReadOnlyList<CategoryDto>> ListCategoriesAsync(CancellationToken cancellationToken) =>
        await context.Categories.OrderBy(category => category.Name).Select(ToCategory).ToListAsync(cancellationToken);

    public Task<CategoryDto?> FindCategoryAsync(int id, CancellationToken cancellationToken) =>
        context.Categories
            .Where(category => category.Id == id).Select(ToCategory).SingleOrDefaultAsync(cancellationToken);

    public Task<bool> HasProductsAsync(int categoryId, CancellationToken cancellationToken) =>
        context.Products.AnyAsync(product => product.CategoryId == categoryId, cancellationToken);

    public async Task<IReadOnlyList<ProductDto>> ListProductsAsync(CancellationToken cancellationToken) =>
        await context.Products.OrderBy(product => product.Name).Select(ToProduct).ToListAsync(cancellationToken);

    public Task<ProductDto?> FindProductAsync(int id, CancellationToken cancellationToken) =>
        context.Products
            .Where(product => product.Id == id).Select(ToProduct).SingleOrDefaultAsync(cancellationToken);
}
