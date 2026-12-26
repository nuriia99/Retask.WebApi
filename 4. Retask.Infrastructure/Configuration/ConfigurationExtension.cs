using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using Retask.Domain.Repositories;
using Retask.Infrastructure.Persistence;
using Retask.Infrastructure.Repositories;

namespace Retask.Infrastructure.Configuration
{
    public static class ConfigurationExtension
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<RetaskDbContext>(options =>
                options.UseNpgsql(config.GetConnectionString("DefaultConnection")));

            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<ITaskItemRepository, TaskItemRepository>();
            services.AddScoped<ITaskCompletionRepository, TaskCompletionRepository>();
            services.AddScoped<IUserRepository, UserRepository>();

            return services;
        }
    }
}
