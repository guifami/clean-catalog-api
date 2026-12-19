using System.ComponentModel.DataAnnotations;
using CleanCatalog.Api.Tokens;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CleanCatalog.Api.Controllers;

public sealed record Credentials(
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "O e-mail é inválido.")]
    string Email,
    [Required(ErrorMessage = "A senha é obrigatória.")]
    string Password);

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public sealed class TokenController(UserManager<IdentityUser> users) : ControllerBase
{
    /// <summary>Troca e-mail e senha por um token de 10 minutos</summary>
    [HttpPost("LoginUser")]
    [ProducesResponseType<UserToken>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(
        Credentials credentials,
        [FromServices] SignInManager<IdentityUser> signIn,
        [FromServices] TokenIssuer tokens)
    {
        // Five wrong passwords close the account for five minutes.
        if (await users.FindByNameAsync(credentials.Email) is { } user
            && (await signIn.CheckPasswordSignInAsync(user, credentials.Password, lockoutOnFailure: true)).Succeeded)
        {
            return Ok(tokens.Issue(credentials.Email, await users.GetRolesAsync(user)));
        }

        return Problem("E-mail ou senha incorretos.", statusCode: StatusCodes.Status401Unauthorized);
    }

    /// <summary>Cadastra outro usuário</summary>
    [HttpPost("CreateUser")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> CreateUser(Credentials credentials)
    {
        var user = new IdentityUser(credentials.Email) { Email = credentials.Email };
        var result = await users.CreateAsync(user, credentials.Password);
        if (result.Succeeded)
        {
            return NoContent();
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(error.Code, error.Description);
        }

        return ValidationProblem();
    }
}
