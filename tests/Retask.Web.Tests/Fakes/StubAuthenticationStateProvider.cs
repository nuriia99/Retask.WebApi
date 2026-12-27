using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace Retask.Web.Tests.Fakes;

internal sealed class StubAuthenticationStateProvider : AuthenticationStateProvider
{
    private readonly ClaimsPrincipal _user;

    public StubAuthenticationStateProvider(ClaimsPrincipal user)
    {
        _user = user;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        return Task.FromResult(new AuthenticationState(_user));
    }
}
