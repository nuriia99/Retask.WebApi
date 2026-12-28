using Retask.Application.Interfaces;
using Retask.WebApi.Services;

namespace Retask.Extensions;

public static class PresentationExtensions
{
    public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.AddProblemDetails();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddPresentationControllers();
        services.AddCorsConfiguration(configuration);
        services.AddRateLimitingConfiguration(configuration);
        services.AddJwtAuthentication();
        services.AddAuthorization();
        services.AddOpenTelemetryConfiguration(configuration);
        services.AddOpenApiDocumentation();

        return services;
    }

    public static WebApplication MapPresentation(this WebApplication app)
    {
        app.UseForwardedHeadersConfiguration();
        app.UseExceptionHandler();
        app.UseHttpsRedirection();
        app.UseCorsConfiguration();
        app.UseRateLimiterConfiguration();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.MapHealthCheckEndpoints();
        app.MapOpenApiDocumentation();

        return app;
    }
}
