namespace Retask.Application.DTOs.Responses.Auth;

public record AuthResponse(int UserId, string Username, string Email, string Token, string RefreshToken);
