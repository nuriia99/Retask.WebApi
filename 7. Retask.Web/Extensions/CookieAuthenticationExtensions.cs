using Microsoft.AspNetCore.Authentication.Cookies;

namespace Retask.Web.Extensions;

public static class CookieAuthenticationExtensions
{
    public const string CookieName = "Retask.Web.Auth";

    public static IServiceCollection AddCookieAuthentication(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddCascadingAuthenticationState();
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = CookieName;
                options.Cookie.HttpOnly = true;
                options.Cookie.SameSite = SameSiteMode.Lax;
                options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
                options.LoginPath = "/login";
                options.AccessDeniedPath = "/login";
                options.ExpireTimeSpan = TimeSpan.FromDays(7);
                options.SlidingExpiration = true;
            });
        services.AddAuthorization();

        return services;
    }
}
