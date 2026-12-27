using Retask.WebApi.Filters;

namespace Retask.Extensions;

public static class MvcExtensions
{
    public static IServiceCollection AddPresentationControllers(this IServiceCollection services)
    {
        services.AddControllers(options => options.Filters.Add<OperationResultFilter>());
        return services;
    }
}
