using System.ComponentModel.DataAnnotations;
using CleanCatalog.Domain;

namespace CleanCatalog.Application.Products;

public sealed record ProductDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    string? Image,
    int CategoryId,
    string CategoryName);

/// <summary>What a person fills in. The limits are the ones of the domain.</summary>
public sealed class ProductInput
{
    [Display(Name = "Nome")]
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(
        Product.MaximumNameLength,
        MinimumLength = Product.MinimumNameLength,
        ErrorMessage = "O nome deve ter de {2} a {1} caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "Descrição")]
    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(
        Product.MaximumDescriptionLength,
        MinimumLength = Product.MinimumDescriptionLength,
        ErrorMessage = "A descrição deve ter de {2} a {1} caracteres.")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "Preço")]
    [Range(
        typeof(decimal),
        "0",
        "99999999.99",
        ParseLimitsInInvariantCulture = true,
        ErrorMessage = "O preço deve ser de 0 a 99.999.999,99.")]
    public decimal Price { get; set; }

    [Display(Name = "Estoque")]
    [Range(0, Product.MaximumStock, ErrorMessage = "O estoque deve ser de {1} a {2}.")]
    public int Stock { get; set; }

    [Display(Name = "Arquivo da imagem")]
    [StringLength(
        Product.MaximumImageLength, ErrorMessage = "O nome da imagem deve ter no máximo {1} caracteres.")]
    public string? Image { get; set; }

    [Display(Name = "Categoria")]
    public int CategoryId { get; set; }

    public static ProductInput From(ProductDto product) => new()
    {
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        Stock = product.Stock,
        Image = product.Image,
        CategoryId = product.CategoryId,
    };
}
