using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace CleanCatalog.Api.Tokens;

public sealed record UserToken(string Token, DateTimeOffset Expiration);

public sealed class TokenIssuer(JwtSettings settings, TimeProvider time)
{
    public const string RoleClaim = "role";

    public UserToken Issue(string email, IEnumerable<string> roles)
    {
        var expiration = time.GetUtcNow().Add(JwtSettings.Lifetime);
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = JwtSettings.Issuer,
            Audience = JwtSettings.Issuer,
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Email, email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                .. roles.Select(role => new Claim(RoleClaim, role)),
            ]),
            IssuedAt = time.GetUtcNow().UtcDateTime,
            Expires = expiration.UtcDateTime,
            SigningCredentials = new SigningCredentials(settings.Key, SecurityAlgorithms.HmacSha256),
        });
        return new UserToken(token, expiration);
    }
}
