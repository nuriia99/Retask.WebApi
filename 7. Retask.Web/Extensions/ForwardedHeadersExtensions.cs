using Microsoft.AspNetCore.HttpOverrides;

namespace Retask.Web.Extensions;

public static class ForwardedHeadersExtensions
{
    public static IApplicationBuilder UseForwardedHeadersConfiguration(this IApplicationBuilder app)
    {
        var options = new ForwardedHeadersOptions
        {
            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
        };
        options.KnownProxies.Clear();
        options.KnownIPNetworks.Clear();

        return app.UseForwardedHeaders(options);
    }
}
