using System.Security.Claims;
using Retask.Web.Services;

namespace Retask.Web.Tests.Fakes;

internal static class ApiClientFactory
{
    public static (ApiClient Client, string? SessionId) Create(
        StubHttpMessageHandler handler,
        BffTokenStore tokenStore,
        bool authenticate = true,
        string accessToken = "access-1",
        string refreshToken = "refresh-1")
    {
        string? sessionId = null;
        var identity = new ClaimsIdentity();
        if (authenticate)
        {
            sessionId = tokenStore.Create(new BffTokens(accessToken, refreshToken));
            identity = new ClaimsIdentity([new Claim(BffClaimTypes.SessionId, sessionId)], "Test");
        }

        var user = new ClaimsPrincipal(identity);
        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost/")
        };
        var client = new ApiClient(httpClient, tokenStore, new StubAuthenticationStateProvider(user));

        return (client, sessionId);
    }
}
