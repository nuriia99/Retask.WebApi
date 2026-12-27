using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace Retask.Extensions;

public static class HealthCheckExtensions
{
    public const string LivePath = "/health/live";
    public const string ReadyPath = "/health";

    public static IEndpointRouteBuilder MapHealthCheckEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapHealthChecks(LivePath, new HealthCheckOptions
        {
            Predicate = _ => false
        }).AllowAnonymous();

        endpoints.MapHealthChecks(ReadyPath).AllowAnonymous();

        return endpoints;
    }
}
