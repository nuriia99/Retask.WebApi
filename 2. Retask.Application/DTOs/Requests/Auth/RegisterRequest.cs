using System.ComponentModel.DataAnnotations;

namespace Retask.Application.DTOs.Requests.Auth;

public record RegisterRequest
{
    [Required, StringLength(100)]
    public required string Username { get; init; }

    [Required, EmailAddress, StringLength(200)]
    public required string Email { get; init; }

    [Required, StringLength(128, MinimumLength = 8)]
    public required string Password { get; init; }
}
