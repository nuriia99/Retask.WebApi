using Retask.Application.DTOs.Responses.Plan;
using Retask.Application.DTOs.Responses.Project;
using Retask.Application.DTOs.Responses.Task;
using Retask.Application.Mappers;
using Retask.Domain.Entities;
using Retask.Domain.Enums;

namespace Retask.Application.Tests.Mappers;

public class MapperExtensionsTests
{
    [Fact]
    public void ToDto_Project_MapsAllFields()
    {
        var createdAt = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        var project = new Project
        {
            Id = 3,
            Name = "Home",
            Description = "House chores",
            CreatedAt = createdAt
        };

        var dto = project.ToDto();

        dto.Should().Be(new ProjectDto(3, "Home", "House chores", createdAt));
    }

    [Fact]
    public void ToDto_Task_MapsAllFields()
    {
        var createdAt = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        var lastCompleted = createdAt.AddDays(1);
        var task = new TaskItem
        {
            Id = 5,
            Title = "Write tests",
            Description = "Cover the plan service",
            EstimatedMinutes = 30,
            RecurrenceDays = 7,
            Priority = Priority.High,
            IsActive = false,
            CreatedAt = createdAt,
            LastCompletedDate = lastCompleted,
            ProjectId = 9,
            Project = new Project { Id = 9, Name = "Work" }
        };

        var dto = task.ToDto();

        dto.Should().Be(new TaskDto(
            5,
            "Write tests",
            "Cover the plan service",
            30,
            7,
            Priority.High,
            false,
            createdAt,
            lastCompleted,
            9,
            "Work"));
    }

    [Fact]
    public void ToDto_TaskWithoutProject_UsesEmptyProjectName()
    {
        var task = new TaskItem { Id = 1, Title = "Orphan", Project = null! };

        var dto = task.ToDto();

        dto.ProjectName.Should().BeEmpty();
    }

    [Fact]
    public void ToPlannedDto_MapsAllFields()
    {
        var task = new TaskItem
        {
            Id = 4,
            Title = "Plan day",
            Description = "Pick today's tasks",
            EstimatedMinutes = 15,
            Priority = Priority.Medium,
            Project = new Project { Name = "Retask" }
        };

        var dto = task.ToPlannedDto();

        dto.Should().Be(new PlannedTaskDto(4, "Plan day", "Pick today's tasks", 15, Priority.Medium, "Retask"));
    }

    [Fact]
    public void ToDto_TaskCompletion_MapsAllFields()
    {
        var completedAt = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        var completion = new TaskCompletion
        {
            Id = 8,
            TaskItemId = 4,
            CompletedAt = completedAt,
            WasCompleted = true,
            Notes = "Done"
        };

        var dto = completion.ToDto();

        dto.Should().Be(new TaskCompletionDto(8, 4, completedAt, true, "Done"));
    }

    [Fact]
    public void ToDailyCompletionDto_MapsTaskTitleAndFields()
    {
        var completedAt = new DateTime(2026, 12, 27, 9, 30, 0, DateTimeKind.Utc);
        var completion = new TaskCompletion
        {
            Id = 3,
            TaskItemId = 5,
            TaskItem = new TaskItem { Id = 5, Title = "Plan the day" },
            CompletedAt = completedAt,
            WasCompleted = true,
            Notes = "Notes"
        };

        var dto = completion.ToDailyCompletionDto();

        dto.Should().Be(new DailyCompletionDto(3, 5, "Plan the day", completedAt, true, "Notes"));
    }

    [Fact]
    public void ToPlannedDto_WithoutProject_UsesEmptyProjectName()
    {
        var task = new TaskItem { Id = 4, Title = "Orphan", Project = null! };

        var dto = task.ToPlannedDto();

        dto.ProjectName.Should().BeEmpty();
    }
}
