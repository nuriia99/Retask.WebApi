using Retask.Application.Interfaces;
using Retask.Domain.Entities;

namespace Retask.Application.Tests.Fakes;

internal sealed class FakeTokenService : ITokenService
{
    public static readonly DateTime RefreshExpiry = new(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private int _refreshCounter;

    public List<User> GeneratedFor { get; } = [];

    public string GenerateAccessToken(User user)
    {
        GeneratedFor.Add(user);
        return $"token-for-{user.Username}";
    }

    public GeneratedRefreshToken GenerateRefreshToken()
    {
        return new GeneratedRefreshToken($"refresh-{++_refreshCounter}", RefreshExpiry);
    }

    public string HashRefreshToken(string refreshToken)
    {
        return $"hash:{refreshToken}";
    }
}
