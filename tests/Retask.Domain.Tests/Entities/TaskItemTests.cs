using Retask.Domain.Entities;
using Retask.Domain.Enums;

namespace Retask.Domain.Tests.Entities;

public class TaskItemTests
{
    private static readonly DateTime Today = new(2026, 12, 26);

    [Fact]
    public void NewTask_HasExpectedDefaults()
    {
        var task = new TaskItem();

        task.Title.Should().BeEmpty();
        task.IsActive.Should().BeTrue();
        task.RecurrenceDays.Should().Be(1);
        task.Priority.Should().Be(Priority.Medium);
        task.LastCompletedDate.Should().BeNull();
    }

    [Fact]
    public void IsDueToday_WhenInactive_ReturnsFalse()
    {
        var task = new TaskItem { IsActive = false, LastCompletedDate = null };

        task.IsDueToday(Today).Should().BeFalse();
    }

    [Fact]
    public void IsDueToday_WhenNeverCompleted_ReturnsTrue()
    {
        var task = new TaskItem { IsActive = true, RecurrenceDays = 7, LastCompletedDate = null };

        task.IsDueToday(Today).Should().BeTrue();
    }

    [Fact]
    public void IsDueToday_WhenRecurrenceElapsed_ReturnsTrue()
    {
        var task = new TaskItem
        {
            RecurrenceDays = 3,
            LastCompletedDate = Today.AddDays(-3)
        };

        task.IsDueToday(Today).Should().BeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void IsDueToday_WhenRecurrenceNotElapsed_ReturnsFalse(int daysAgo)
    {
        var task = new TaskItem
        {
            RecurrenceDays = 3,
            LastCompletedDate = Today.AddDays(-daysAgo)
        };

        task.IsDueToday(Today).Should().BeFalse();
    }

    [Fact]
    public void IsDueToday_WhenLastCompletionIsInTheFuture_ReturnsFalse()
    {
        var task = new TaskItem
        {
            RecurrenceDays = 1,
            LastCompletedDate = Today.AddDays(1)
        };

        task.IsDueToday(Today).Should().BeFalse();
    }
}
