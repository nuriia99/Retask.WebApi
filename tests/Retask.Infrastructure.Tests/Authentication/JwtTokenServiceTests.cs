using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Retask.Domain.Constants;
using Retask.Domain.Entities;
using Retask.Infrastructure.Authentication;

namespace Retask.Infrastructure.Tests.Authentication;

public class JwtTokenServiceTests
{
    private static readonly JwtSettings Settings = new()
    {
        Key = "test-signing-key-that-is-long-enough-for-hs256",
        Issuer = "Retask.Tests",
        Audience = "Retask.Tests",
        AccessTokenMinutes = 15,
        RefreshTokenExpiresDays = 30
    };

    private readonly JwtTokenService _sut = new(Options.Create(Settings));

    [Fact]
    public void GenerateAccessToken_IncludesUserClaimsIssuerAudienceAndExpiry()
    {
        var user = new User
        {
            Id = 42,
            Username = "nuria",
            Email = "nuria@example.com",
            IsAdmin = true
        };

        var token = _sut.GenerateAccessToken(user);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        jwt.Issuer.Should().Be(Settings.Issuer);
        jwt.Audiences.Should().Contain(Settings.Audience);
        jwt.Claims.Should().Contain(c => c.Type == ClaimTypes.NameIdentifier && c.Value == "42");
        jwt.Claims.Should().Contain(c => c.Type == ClaimTypes.Email && c.Value == "nuria@example.com");
        jwt.Claims.Should().Contain(c => c.Type == ClaimTypes.Name && c.Value == "nuria");
        jwt.Claims.Should().Contain(c => c.Type == ClaimsConstants.IsAdmin && c.Value == "true");
        jwt.ValidTo.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(Settings.AccessTokenMinutes), TimeSpan.FromMinutes(1));
    }

    [Fact]
    public void GenerateAccessToken_WhenUserIsNotAdmin_EmitsFalseClaim()
    {
        var user = new User { Id = 7, Username = "demo", Email = "demo@example.com", IsAdmin = false };

        var token = _sut.GenerateAccessToken(user);

        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        jwt.Claims.Should().Contain(c => c.Type == ClaimsConstants.IsAdmin && c.Value == "false");
    }

    [Fact]
    public void GenerateRefreshToken_ReturnsUniqueTokenWithConfiguredExpiry()
    {
        var before = DateTime.UtcNow.AddMinutes(-1);

        var first = _sut.GenerateRefreshToken();
        var second = _sut.GenerateRefreshToken();

        first.Token.Should().NotBeNullOrWhiteSpace();
        first.Token.Should().NotBe(second.Token);
        first.ExpiresAt.Should().BeCloseTo(before.AddDays(Settings.RefreshTokenExpiresDays), TimeSpan.FromMinutes(2));
    }

    [Fact]
    public void HashRefreshToken_IsDeterministicHexHash()
    {
        var hash = _sut.HashRefreshToken("refresh-token");

        hash.Should().HaveLength(64);
        hash.Should().MatchRegex("^[0-9A-F]{64}$");
        hash.Should().Be(_sut.HashRefreshToken("refresh-token"));
        hash.Should().NotBe(_sut.HashRefreshToken("other-token"));
    }
}
