using System.Diagnostics.CodeAnalysis;

namespace CleanCatalog.Domain;

public sealed class Category : Entity
{
    public const int MinimumNameLength = 3;
    public const int MaximumNameLength = 100;

    public Category(string name) => Rename(name);

    public string Name { get; private set; }

    [MemberNotNull(nameof(Name))]
    public void Rename(string name)
    {
        DomainException.When(string.IsNullOrWhiteSpace(name), nameof(Name), "O nome é obrigatório.");
        DomainException.When(
            name.Length is < MinimumNameLength or > MaximumNameLength,
            nameof(Name),
            $"O nome deve ter de {MinimumNameLength} a {MaximumNameLength} caracteres.");
        Name = name;
    }
}
