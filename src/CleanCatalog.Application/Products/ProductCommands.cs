using CleanCatalog.Domain;

namespace CleanCatalog.Application.Products;

/// <summary>Answers with the id of the new product.</summary>
public sealed record CreateProduct(ProductInput Input);

/// <summary>Answers false when the product does not exist.</summary>
public sealed record ChangeProduct(int Id, ProductInput Input);

/// <summary>Answers false when the product does not exist.</summary>
public sealed record RemoveProduct(int Id);

internal sealed class CreateProductHandler(IRepository<Product> products, IRepository<Category> categories)
    : IHandler<CreateProduct, int>
{
    public async Task<int> HandleAsync(CreateProduct request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        await categories.RequireAsync(input.CategoryId, cancellationToken);
        var product = new Product(
            input.Name, input.Description, input.Price, input.Stock, input.Image, input.CategoryId);
        products.Add(product);
        await products.SaveAsync(cancellationToken);
        return product.Id;
    }
}

internal sealed class ChangeProductHandler(IRepository<Product> products, IRepository<Category> categories)
    : IHandler<ChangeProduct, bool>
{
    public async Task<bool> HandleAsync(ChangeProduct request, CancellationToken cancellationToken)
    {
        if (await products.FindAsync(request.Id, cancellationToken) is not { } product)
        {
            return false;
        }

        var input = request.Input;
        await categories.RequireAsync(input.CategoryId, cancellationToken);
        product.Describe(
            input.Name, input.Description, input.Price, input.Stock, input.Image, input.CategoryId);
        await products.SaveAsync(cancellationToken);
        return true;
    }
}

internal sealed class RemoveProductHandler(IRepository<Product> products) : IHandler<RemoveProduct, bool>
{
    public async Task<bool> HandleAsync(RemoveProduct request, CancellationToken cancellationToken)
    {
        if (await products.FindAsync(request.Id, cancellationToken) is not { } product)
        {
            return false;
        }

        products.Remove(product);
        await products.SaveAsync(cancellationToken);
        return true;
    }
}

internal static class CategoryCheck
{
    public static async Task RequireAsync(
        this IRepository<Category> categories, int id, CancellationToken cancellationToken) =>
        DomainException.When(
            await categories.FindAsync(id, cancellationToken) is null,
            nameof(ProductInput.CategoryId),
            "Escolha uma categoria que exista.");
}
