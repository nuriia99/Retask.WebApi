using System.ComponentModel.DataAnnotations;

namespace Retask.Application.DTOs.Requests.Auth;

public record LoginRequest
{
    [Required, EmailAddress, StringLength(200)]
    public required string Email { get; init; }

    [Required, StringLength(128)]
    public required string Password { get; init; }
}
