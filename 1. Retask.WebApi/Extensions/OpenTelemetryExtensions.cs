using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Retask.WebApi.Configuration;

namespace Retask.Extensions;

public static class OpenTelemetryExtensions
{
    public static IServiceCollection AddOpenTelemetryConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection(OpenTelemetrySettings.SectionName).Get<OpenTelemetrySettings>()
            ?? new OpenTelemetrySettings();
        var hasOtlpEndpoint = !string.IsNullOrWhiteSpace(settings.OtlpEndpoint);

        services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService(settings.ServiceName))
            .WithTracing(tracing =>
            {
                tracing.AddAspNetCoreInstrumentation();
                if (hasOtlpEndpoint)
                {
                    tracing.AddOtlpExporter(options => options.Endpoint = new Uri(settings.OtlpEndpoint!));
                }
            })
            .WithMetrics(metrics =>
            {
                metrics.AddAspNetCoreInstrumentation();
                if (hasOtlpEndpoint)
                {
                    metrics.AddOtlpExporter(options => options.Endpoint = new Uri(settings.OtlpEndpoint!));
                }
            });

        return services;
    }
}
