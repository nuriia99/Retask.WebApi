namespace Retask.WebApi.Configuration;

public sealed class OpenTelemetrySettings
{
    public const string SectionName = "OpenTelemetry";

    public string ServiceName { get; set; } = "Retask.WebApi";

    public string? OtlpEndpoint { get; set; }
}
