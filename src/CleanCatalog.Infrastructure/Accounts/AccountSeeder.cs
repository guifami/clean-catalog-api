using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace CleanCatalog.Infrastructure.Accounts;

/// <summary>Creates the administrator given in the settings, because nobody can register as one.</summary>
internal sealed class AccountSeeder(
    UserManager<IdentityUser> users, RoleManager<IdentityRole> roles, IConfiguration configuration)
{
    public async Task SeedAsync()
    {
        if (!await roles.RoleExistsAsync(Roles.Admin))
        {
            Check(await roles.CreateAsync(new IdentityRole(Roles.Admin)));
        }

        var (email, password) = (configuration["Admin:Email"], configuration["Admin:Password"]);
        if (string.IsNullOrEmpty(email)
            || string.IsNullOrEmpty(password)
            || await users.FindByNameAsync(email) is not null)
        {
            return;
        }

        var admin = new IdentityUser(email) { Email = email };
        Check(await users.CreateAsync(admin, password));
        Check(await users.AddToRoleAsync(admin, Roles.Admin));
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                "The administrator could not be created: "
                + string.Join(' ', result.Errors.Select(error => error.Description)));
        }
    }
}
