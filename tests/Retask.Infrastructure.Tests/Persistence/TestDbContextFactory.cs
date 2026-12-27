using Microsoft.EntityFrameworkCore;
using Retask.Infrastructure.Persistence;

namespace Retask.Infrastructure.Tests.Persistence;

internal static class TestDbContextFactory
{
    public static RetaskDbContext Create()
    {
        var options = new DbContextOptionsBuilder<RetaskDbContext>()
            .UseNpgsql("Host=localhost;Database=retask_tests")
            .Options;

        return new RetaskDbContext(options);
    }
}
