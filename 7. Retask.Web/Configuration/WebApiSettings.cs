namespace Retask.Web.Configuration;

public sealed class WebApiSettings
{
    public const string SectionName = "WebApi";

    public string BaseUrl { get; set; } = "http://localhost:5294";
}
