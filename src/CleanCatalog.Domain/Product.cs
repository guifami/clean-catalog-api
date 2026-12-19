using System.Diagnostics.CodeAnalysis;

namespace CleanCatalog.Domain;

public sealed class Product : Entity
{
    public const int MinimumNameLength = 3;
    public const int MaximumNameLength = 100;
    public const int MinimumDescriptionLength = 5;
    public const int MaximumDescriptionLength = 200;
    public const int MaximumStock = 9999;
    public const int MaximumImageLength = 250;

    public Product(string name, string description, decimal price, int stock, string? image, int categoryId) =>
        Describe(name, description, price, stock, image, categoryId);

    public string Name { get; private set; }

    public string Description { get; private set; }

    public decimal Price { get; private set; }

    public int Stock { get; private set; }

    /// <summary>Name of a file in the images folder of the website, when there is a picture.</summary>
    public string? Image { get; private set; }

    public int CategoryId { get; private set; }

    public Category? Category { get; private set; }

    [MemberNotNull(nameof(Name), nameof(Description))]
    public void Describe(
        string name, string description, decimal price, int stock, string? image, int categoryId)
    {
        DomainException.When(string.IsNullOrWhiteSpace(name), nameof(Name), "O nome é obrigatório.");
        DomainException.When(
            name.Length is < MinimumNameLength or > MaximumNameLength,
            nameof(Name),
            $"O nome deve ter de {MinimumNameLength} a {MaximumNameLength} caracteres.");
        DomainException.When(
            string.IsNullOrWhiteSpace(description), nameof(Description), "A descrição é obrigatória.");
        DomainException.When(
            description.Length is < MinimumDescriptionLength or > MaximumDescriptionLength,
            nameof(Description),
            $"A descrição deve ter de {MinimumDescriptionLength} a {MaximumDescriptionLength} caracteres.");
        DomainException.When(price < 0, nameof(Price), "O preço não pode ser negativo.");
        DomainException.When(
            stock is < 0 or > MaximumStock, nameof(Stock), $"O estoque deve ser de 0 a {MaximumStock}.");
        DomainException.When(
            image?.Length > MaximumImageLength,
            nameof(Image),
            $"O nome da imagem deve ter no máximo {MaximumImageLength} caracteres.");

        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        Image = image;
        CategoryId = categoryId;
    }
}
