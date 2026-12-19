using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace CleanCatalog.Api.Tokens;

/// <param name="Secret">Signs the tokens. Whoever knows it can enter as any user.</param>
public sealed record JwtSettings(string Secret)
{
    public const string Issuer = "clean-catalog-api";

    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

    private const int MinimumSecretBytes = 32;

    public SymmetricSecurityKey Key { get; } = Encoding.UTF8.GetByteCount(Secret) >= MinimumSecretBytes
        ? new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Secret))
        : throw new ArgumentException($"The JWT secret needs at least {MinimumSecretBytes} bytes", nameof(Secret));
}
