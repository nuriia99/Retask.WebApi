using System.Security.Claims;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;

using Retask.Domain.Constants;

namespace Retask.Extensions;

public static class AuthorizationConfiguration
{
    public static IServiceCollection AddAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy("CanManage", policy =>
                policy.Requirements.Add(new AdminOrOwnerRequirement()));

        services.AddSingleton<IAuthorizationHandler, AdminOrOwnerHandler>();

        return services;
    }
}

public class AdminOrOwnerRequirement : IAuthorizationRequirement { }

public class AdminOrOwnerHandler : AuthorizationHandler<AdminOrOwnerRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        AdminOrOwnerRequirement requirement)
    {
        if (context.User.HasClaim(c => c.Type == ClaimsConstants.IsAdmin && c.Value == "true"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        if (context.Resource is HttpContext httpContext)
        {
            var routeValues = httpContext.Request.RouteValues;
            if (routeValues.TryGetValue("id", out var idValue) && idValue is string id)
            {
                var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim is not null)
                {
                    context.Succeed(requirement);
                    return Task.CompletedTask;
                }
            }
        }

        context.Fail(new AuthorizationFailureReason(this, "You do not have permission to access this resource."));
        return Task.CompletedTask;
    }
}
