using System.ComponentModel.DataAnnotations;

namespace Retask.Application.DTOs.Requests.Auth;

public record RefreshTokenRequest
{
    [Required, StringLength(512)]
    public required string RefreshToken { get; init; }
}
