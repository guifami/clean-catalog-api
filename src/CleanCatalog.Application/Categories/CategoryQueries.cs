namespace CleanCatalog.Application.Categories;

public sealed record ListCategories;

public sealed record FindCategory(int Id);

internal sealed class ListCategoriesHandler(ICatalogReader reader)
    : IHandler<ListCategories, IReadOnlyList<CategoryDto>>
{
    public Task<IReadOnlyList<CategoryDto>> HandleAsync(
        ListCategories request, CancellationToken cancellationToken) =>
        reader.ListCategoriesAsync(cancellationToken);
}

internal sealed class FindCategoryHandler(ICatalogReader reader) : IHandler<FindCategory, CategoryDto?>
{
    public Task<CategoryDto?> HandleAsync(FindCategory request, CancellationToken cancellationToken) =>
        reader.FindCategoryAsync(request.Id, cancellationToken);
}
