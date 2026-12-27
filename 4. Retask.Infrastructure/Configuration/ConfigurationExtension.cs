using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Retask.Application.Interfaces;
using Retask.Domain.Repositories;
using Retask.Infrastructure.Authentication;
using Retask.Infrastructure.Persistence;
using Retask.Infrastructure.Repositories;

namespace Retask.Infrastructure.Configuration;

public static class ConfigurationExtension
{
    public const string DatabaseHealthCheckName = "database";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<RetaskDbContext>(options =>
            options.UseNpgsql(config.GetConnectionString("DefaultConnection")));

        services.AddHealthChecks()
            .AddDbContextCheck<RetaskDbContext>(DatabaseHealthCheckName);

        services.AddOptions<JwtSettings>()
            .Bind(config.GetSection(JwtSettings.SectionName))
            .Validate(settings => !string.IsNullOrWhiteSpace(settings.Key), "Jwt:Key is required.")
            .Validate(settings => settings.Key.Length >= 32, "Jwt:Key must be at least 32 characters.")
            .Validate(settings => !string.IsNullOrWhiteSpace(settings.Issuer), "Jwt:Issuer is required.")
            .Validate(settings => !string.IsNullOrWhiteSpace(settings.Audience), "Jwt:Audience is required.")
            .Validate(settings => settings.AccessTokenMinutes is > 0 and <= 1440, "Jwt:AccessTokenMinutes must be between 1 and 1440.")
            .Validate(settings => settings.RefreshTokenExpiresDays is > 0 and <= 365, "Jwt:RefreshTokenExpiresDays must be between 1 and 365.")
            .ValidateOnStart();

        services.AddSingleton<ITokenService, JwtTokenService>();
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();

        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ITaskItemRepository, TaskItemRepository>();
        services.AddScoped<ITaskCompletionRepository, TaskCompletionRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        return services;
    }
}
