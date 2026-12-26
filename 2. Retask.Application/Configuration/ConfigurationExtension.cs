using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

using Retask.Application.Interfaces;
using Retask.Application.Services;

namespace Retask.Application.Configuration;

public static class ConfigurationExtension
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IPlanService, PlanService>();

        return services;
    }
}
