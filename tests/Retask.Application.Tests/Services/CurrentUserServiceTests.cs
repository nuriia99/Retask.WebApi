using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Retask.Application.Services;
using Retask.Domain.Constants;

namespace Retask.Application.Tests.Services;

public class CurrentUserServiceTests
{
    [Fact]
    public void UserId_ParsesNameIdentifierClaim()
    {
        var sut = CreateService(CreatePrincipal(new Claim(ClaimTypes.NameIdentifier, "42")));

        sut.UserId.Should().Be(42);
        sut.IsAuthenticated.Should().BeTrue();
    }

    [Fact]
    public void UserId_WhenClaimIsMissing_ReturnsNull()
    {
        var sut = CreateService(CreatePrincipal());

        sut.UserId.Should().BeNull();
        sut.IsAuthenticated.Should().BeFalse();
    }

    [Fact]
    public void UserId_WhenClaimIsNotAnInteger_ReturnsNull()
    {
        var sut = CreateService(CreatePrincipal(new Claim(ClaimTypes.NameIdentifier, "not-a-number")));

        sut.UserId.Should().BeNull();
        sut.IsAuthenticated.Should().BeFalse();
    }

    [Fact]
    public void IsAdmin_WhenClaimIsTrue_ReturnsTrue()
    {
        var sut = CreateService(CreatePrincipal(
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimsConstants.IsAdmin, "true")));

        sut.IsAdmin.Should().BeTrue();
    }

    [Theory]
    [InlineData("false")]
    [InlineData("not-a-bool")]
    public void IsAdmin_WhenClaimIsNotTrue_ReturnsFalse(string value)
    {
        var sut = CreateService(CreatePrincipal(
            new Claim(ClaimTypes.NameIdentifier, "1"),
            new Claim(ClaimsConstants.IsAdmin, value)));

        sut.IsAdmin.Should().BeFalse();
    }

    [Fact]
    public void CanAccess_WhenOwner_ReturnsTrue()
    {
        var sut = CreateService(CreatePrincipal(new Claim(ClaimTypes.NameIdentifier, "7")));

        sut.CanAccess(7).Should().BeTrue();
    }

    [Fact]
    public void CanAccess_WhenNotOwnerAndNotAdmin_ReturnsFalse()
    {
        var sut = CreateService(CreatePrincipal(new Claim(ClaimTypes.NameIdentifier, "7")));

        sut.CanAccess(8).Should().BeFalse();
    }

    [Fact]
    public void CanAccess_WhenAdmin_ReturnsTrueForAnyOwner()
    {
        var sut = CreateService(CreatePrincipal(
            new Claim(ClaimTypes.NameIdentifier, "7"),
            new Claim(ClaimsConstants.IsAdmin, "true")));

        sut.CanAccess(8).Should().BeTrue();
    }

    [Fact]
    public void UserId_WhenHttpContextIsMissing_ReturnsNull()
    {
        var sut = new CurrentUserService(new HttpContextAccessor());

        sut.UserId.Should().BeNull();
        sut.IsAdmin.Should().BeFalse();
        sut.IsAuthenticated.Should().BeFalse();
        sut.CanAccess(1).Should().BeFalse();
    }

    private static CurrentUserService CreateService(ClaimsPrincipal user)
    {
        var accessor = new HttpContextAccessor
        {
            HttpContext = new DefaultHttpContext { User = user }
        };

        return new CurrentUserService(accessor);
    }

    private static ClaimsPrincipal CreatePrincipal(params Claim[] claims)
    {
        return new ClaimsPrincipal(new ClaimsIdentity(claims, "Test"));
    }
}
