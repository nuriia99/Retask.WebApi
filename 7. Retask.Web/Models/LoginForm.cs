using System.ComponentModel.DataAnnotations;

namespace Retask.Web.Models;

public sealed class LoginForm
{
    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(128)]
    public string Password { get; set; } = string.Empty;
}
