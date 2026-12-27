using Retask.Domain.Entities;

namespace Retask.Application.Interfaces;

public sealed record GeneratedRefreshToken(string Token, DateTime ExpiresAt);

public interface ITokenService
{
    string GenerateAccessToken(User user);

    GeneratedRefreshToken GenerateRefreshToken();

    string HashRefreshToken(string refreshToken);
}
