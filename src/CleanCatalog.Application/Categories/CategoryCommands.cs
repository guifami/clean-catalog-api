using CleanCatalog.Domain;

namespace CleanCatalog.Application.Categories;

/// <summary>Answers with the id of the new category.</summary>
public sealed record CreateCategory(CategoryInput Input);

/// <summary>Answers false when the category does not exist.</summary>
public sealed record RenameCategory(int Id, CategoryInput Input);

/// <summary>Answers false when the category does not exist.</summary>
public sealed record RemoveCategory(int Id);

internal sealed class CreateCategoryHandler(IRepository<Category> categories) : IHandler<CreateCategory, int>
{
    public async Task<int> HandleAsync(CreateCategory request, CancellationToken cancellationToken)
    {
        var category = new Category(request.Input.Name);
        categories.Add(category);
        await categories.SaveAsync(cancellationToken);
        return category.Id;
    }
}

internal sealed class RenameCategoryHandler(IRepository<Category> categories) : IHandler<RenameCategory, bool>
{
    public async Task<bool> HandleAsync(RenameCategory request, CancellationToken cancellationToken)
    {
        if (await categories.FindAsync(request.Id, cancellationToken) is not { } category)
        {
            return false;
        }

        category.Rename(request.Input.Name);
        await categories.SaveAsync(cancellationToken);
        return true;
    }
}

internal sealed class RemoveCategoryHandler(IRepository<Category> categories, ICatalogReader reader)
    : IHandler<RemoveCategory, bool>
{
    public async Task<bool> HandleAsync(RemoveCategory request, CancellationToken cancellationToken)
    {
        if (await categories.FindAsync(request.Id, cancellationToken) is not { } category)
        {
            return false;
        }

        DomainException.When(
            await reader.HasProductsAsync(request.Id, cancellationToken),
            string.Empty,
            "A categoria ainda tem produtos.");
        categories.Remove(category);
        await categories.SaveAsync(cancellationToken);
        return true;
    }
}
