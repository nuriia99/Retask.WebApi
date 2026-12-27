using Microsoft.EntityFrameworkCore;

using Retask.Domain.Entities;

namespace Retask.Infrastructure.Persistence;

public class RetaskDbContext : DbContext
{
    public RetaskDbContext(DbContextOptions<RetaskDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();
    public DbSet<TaskCompletion> TaskCompletions => Set<TaskCompletion>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RetaskDbContext).Assembly);
    }
}
