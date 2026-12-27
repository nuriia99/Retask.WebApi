using Microsoft.Extensions.Options;
using Retask.Web.Configuration;
using Retask.Web.Services;

namespace Retask.Web.Extensions;

public static class BffApiExtensions
{
    public static IServiceCollection AddBffApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<WebApiSettings>()
            .Bind(configuration.GetSection(WebApiSettings.SectionName))
            .Validate(settings => Uri.TryCreate(settings.BaseUrl, UriKind.Absolute, out _), "WebApi:BaseUrl must be an absolute URI.")
            .ValidateOnStart();

        services.AddHttpClient<ApiClient>((serviceProvider, client) =>
        {
            var settings = serviceProvider.GetRequiredService<IOptions<WebApiSettings>>().Value;
            client.BaseAddress = new Uri(settings.BaseUrl);
        });
        services.AddSingleton<BffTokenStore>();
        services.AddScoped<BffAuthService>();

        return services;
    }
}
