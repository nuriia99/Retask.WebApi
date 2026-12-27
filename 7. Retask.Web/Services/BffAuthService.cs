using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Retask.Web.Models;

namespace Retask.Web.Services;

public sealed class BffAuthService
{
    private readonly BffTokenStore _tokenStore;
    private readonly ApiClient _apiClient;

    public BffAuthService(BffTokenStore tokenStore, ApiClient apiClient)
    {
        _tokenStore = tokenStore;
        _apiClient = apiClient;
    }

    public async Task SignInAsync(HttpContext httpContext, AuthResultDto auth)
    {
        var sessionId = _tokenStore.Create(new BffTokens(auth.Token, auth.RefreshToken));
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, auth.UserId.ToString()),
            new(ClaimTypes.Name, auth.Username),
            new(ClaimTypes.Email, auth.Email),
            new(BffClaimTypes.SessionId, sessionId)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = true });
    }

    public async Task SignOutAsync(HttpContext httpContext, CancellationToken cancellationToken = default)
    {
        var sessionId = httpContext.User.FindFirst(BffClaimTypes.SessionId)?.Value;
        if (sessionId is not null && _tokenStore.TryGet(sessionId, out var tokens))
        {
            await _apiClient.LogoutAsync(tokens.RefreshToken, cancellationToken);
            _tokenStore.Remove(sessionId);
        }

        await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
