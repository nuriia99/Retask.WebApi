using Microsoft.EntityFrameworkCore;
using Retask.Infrastructure.Persistence;
using Retask.Infrastructure.Repositories;
using Retask.Infrastructure.Tests.Persistence;

namespace Retask.Infrastructure.Tests.Repositories;

public class TaskItemRepositoryTests
{
    [Fact]
    public void ApplyDueFilter_TranslatesToSql()
    {
        using var context = TestDbContextFactory.Create();

        var query = TaskItemRepository.ApplyDueFilter(context.TaskItems, new DateTime(2026, 12, 27), 1);
        var sql = query.ToQueryString();

        sql.Should().Contain("WHERE");
        sql.Should().Contain("\"IsActive\"");
        sql.Should().Contain("\"LastCompletedDate\"");
        sql.Should().Contain("\"RecurrenceDays\"");
        sql.Should().Contain("\"CreatedByUserId\"");
    }
}
