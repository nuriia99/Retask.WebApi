namespace Retask.Application.DTOs.Responses.Auth;

public record UserProfileDto(int Id, string Username, string Email, bool IsAdmin, DateTime CreatedAt);
