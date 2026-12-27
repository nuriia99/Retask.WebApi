using Retask.Application.Interfaces;
using Retask.WebApi.Services;

namespace Retask.Extensions;

public static class PresentationExtensions
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddPresentationControllers();
        services.AddJwtAuthentication();
        services.AddAuthorization();
        services.AddOpenApiDocumentation();

        return services;
    }

    public static WebApplication MapPresentation(this WebApplication app)
    {
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();
        app.MapOpenApiDocumentation();

        return app;
    }
}
