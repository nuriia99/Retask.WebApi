using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Retask.Web.Models;
using Retask.Web.Services;
using Retask.Web.Tests.Fakes;

namespace Retask.Web.Tests.Services;

public class BffAuthServiceTests
{
    private readonly BffTokenStore _tokenStore = new();
    private readonly FakeAuthenticationService _authenticationService = new();

    [Fact]
    public async Task SignInAsync_CreatesSessionCookiePrincipalAndStoresTokens()
    {
        var (service, _) = CreateService(new StubHttpMessageHandler());
        var httpContext = CreateHttpContext();
        var auth = new AuthResultDto(5, "nuria", "nuria@example.com", "access-1", "refresh-1");

        await service.SignInAsync(httpContext, auth);

        _authenticationService.SignedInScheme.Should().Be(CookieAuthenticationDefaults.AuthenticationScheme);
        _authenticationService.SignedInPrincipal.Should().NotBeNull();
        var principal = _authenticationService.SignedInPrincipal!;
        principal.FindFirst(ClaimTypes.NameIdentifier)!.Value.Should().Be("5");
        principal.FindFirst(ClaimTypes.Name)!.Value.Should().Be("nuria");
        principal.FindFirst(ClaimTypes.Email)!.Value.Should().Be("nuria@example.com");
        var sessionId = principal.FindFirst(BffClaimTypes.SessionId)!.Value;
        _tokenStore.TryGet(sessionId, out var tokens).Should().BeTrue();
        tokens.AccessToken.Should().Be("access-1");
        tokens.RefreshToken.Should().Be("refresh-1");
    }

    [Fact]
    public async Task SignOutAsync_RevokesApiTokenRemovesSessionAndSignsOut()
    {
        var handler = new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.NoContent));
        var (service, _) = CreateService(handler);
        var httpContext = CreateHttpContext();
        await service.SignInAsync(httpContext, new AuthResultDto(5, "nuria", "nuria@example.com", "access-1", "refresh-1"));
        var principal = _authenticationService.SignedInPrincipal!;
        httpContext.User = principal;
        var sessionId = principal.FindFirst(BffClaimTypes.SessionId)!.Value;

        await service.SignOutAsync(httpContext);

        handler.Uris.Should().Equal("http://localhost/api/auth/logout");
        _tokenStore.TryGet(sessionId, out _).Should().BeFalse();
        _authenticationService.SignedOutScheme.Should().Be(CookieAuthenticationDefaults.AuthenticationScheme);
    }

    private (BffAuthService Service, ApiClient Client) CreateService(StubHttpMessageHandler handler)
    {
        var (client, _) = ApiClientFactory.Create(handler, _tokenStore, authenticate: false);
        return (new BffAuthService(_tokenStore, client), client);
    }

    private DefaultHttpContext CreateHttpContext()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IAuthenticationService>(_authenticationService);
        return new DefaultHttpContext
        {
            RequestServices = services.BuildServiceProvider()
        };
    }
}
