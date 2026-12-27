using Retask.Domain.Entities;

namespace Retask.Domain.Tests.Entities;

public class RefreshTokenTests
{
    private static readonly DateTime Now = new(2026, 12, 27, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void IsActive_WhenNotRevokedAndNotExpired_ReturnsTrue()
    {
        var token = new RefreshToken { ExpiresAt = Now.AddMinutes(1) };

        token.IsActive(Now).Should().BeTrue();
    }

    [Fact]
    public void IsActive_WhenRevoked_ReturnsFalse()
    {
        var token = new RefreshToken
        {
            ExpiresAt = Now.AddHours(1),
            RevokedAt = Now.AddMinutes(-1)
        };

        token.IsActive(Now).Should().BeFalse();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void IsActive_WhenExpired_ReturnsFalse(int minutesOffset)
    {
        var token = new RefreshToken { ExpiresAt = Now.AddMinutes(minutesOffset) };

        token.IsActive(Now).Should().BeFalse();
    }
}
