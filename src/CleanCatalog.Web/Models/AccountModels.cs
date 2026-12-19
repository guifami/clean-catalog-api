using System.ComponentModel.DataAnnotations;

namespace CleanCatalog.Web.Models;

public class LoginModel
{
    [Display(Name = "E-mail")]
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "O e-mail é inválido.")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Senha")]
    [Required(ErrorMessage = "A senha é obrigatória.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}

public sealed class RegisterModel : LoginModel
{
    [Display(Name = "Confirme a senha")]
    [Compare(nameof(Password), ErrorMessage = "As senhas são diferentes.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = string.Empty;
}
