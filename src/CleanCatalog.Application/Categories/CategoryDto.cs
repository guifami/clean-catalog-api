using System.ComponentModel.DataAnnotations;
using CleanCatalog.Domain;

namespace CleanCatalog.Application.Categories;

public sealed record CategoryDto(int Id, string Name);

/// <summary>What a person fills in. The limits are the ones of the domain.</summary>
public sealed class CategoryInput
{
    [Display(Name = "Nome")]
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(
        Category.MaximumNameLength,
        MinimumLength = Category.MinimumNameLength,
        ErrorMessage = "O nome deve ter de {2} a {1} caracteres.")]
    public string Name { get; set; } = string.Empty;
}
