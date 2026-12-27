namespace Retask.Web.Models;

public sealed record AuthResultDto(int UserId, string Username, string Email, string Token, string RefreshToken);
