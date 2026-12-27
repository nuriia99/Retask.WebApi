using System.ComponentModel.DataAnnotations;

namespace Retask.Application.DTOs.Requests.Auth;

public record ChangePasswordRequest
{
    [Required, StringLength(128)]
    public required string CurrentPassword { get; init; }

    [Required, StringLength(128, MinimumLength = 8)]
    public required string NewPassword { get; init; }
}
