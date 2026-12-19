using Microsoft.AspNetCore.Identity;

namespace CleanCatalog.Infrastructure.Accounts;

/// <summary>The messages that somebody can see when registering.</summary>
internal sealed class PortugueseIdentityErrors : IdentityErrorDescriber
{
    public override IdentityError DuplicateUserName(string userName) =>
        Error(nameof(DuplicateUserName), "Este e-mail já está cadastrado.");

    public override IdentityError InvalidUserName(string? userName) =>
        Error(nameof(InvalidUserName), "O e-mail tem caracteres que não são aceitos.");

    public override IdentityError PasswordTooShort(int length) =>
        Error(nameof(PasswordTooShort), $"A senha deve ter no mínimo {length} caracteres.");

    public override IdentityError PasswordRequiresDigit() =>
        Error(nameof(PasswordRequiresDigit), "A senha deve ter um número.");

    public override IdentityError PasswordRequiresLower() =>
        Error(nameof(PasswordRequiresLower), "A senha deve ter uma letra minúscula.");

    public override IdentityError PasswordRequiresUpper() =>
        Error(nameof(PasswordRequiresUpper), "A senha deve ter uma letra maiúscula.");

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Error(nameof(PasswordRequiresNonAlphanumeric), "A senha deve ter um símbolo.");

    private static IdentityError Error(string code, string description) =>
        new() { Code = code, Description = description };
}
