using Retask.Application.DTOs.Requests.Plan;
using Retask.Application.Services;
using Retask.Application.Tests.Fakes;
using Retask.Domain.Entities;
using Retask.Domain.Enums;
using Retask.XCutting.HandleErrors;

namespace Retask.Application.Tests.Services;

public class PlanServiceTests
{
    private const int OwnerId = 1;

    private readonly FakeTaskItemRepository _tasks = new();
    private readonly FakeTaskCompletionRepository _completions = new();
    private readonly FakeCurrentUserService _currentUser = new() { UserId = OwnerId };
    private readonly PlanService _sut;

    public PlanServiceTests()
    {
        _sut = new PlanService(_tasks, _completions, _currentUser);
    }

    [Fact]
    public async Task GetDailyPlanAsync_OrdersByPriorityThenEstimatedMinutesAndFitsBudget()
    {
        _tasks.Seed(
            CreateTask(1, Priority.Low, 5),
            CreateTask(2, Priority.High, 60),
            CreateTask(3, Priority.Medium, 20),
            CreateTask(4, Priority.High, 30));

        var plan = await GetPlanAsync(100);

        plan.Tasks.Select(t => t.Id).Should().Equal(4, 2, 1);
        plan.TotalMinutesAvailable.Should().Be(100);
        plan.TotalMinutesPlanned.Should().Be(95);
    }

    [Fact]
    public async Task GetDailyPlanAsync_WhenNoTasksAreDue_ReturnsEmptyPlan()
    {
        _tasks.Seed(CreateTask(1, Priority.High, 10, isActive: false));

        var plan = await GetPlanAsync(60);

        plan.Tasks.Should().BeEmpty();
        plan.TotalMinutesAvailable.Should().Be(60);
        plan.TotalMinutesPlanned.Should().Be(0);
    }

    [Fact]
    public async Task GetDailyPlanAsync_ExcludesTasksFromOtherUsersAndTasksNotDue()
    {
        _tasks.Seed(
            CreateTask(1, Priority.Medium, 10, ownerId: OwnerId),
            CreateTask(2, Priority.High, 20, ownerId: 2),
            CreateTask(3, Priority.High, 30, ownerId: OwnerId, lastCompletedDate: DateTime.UtcNow.Date));

        var plan = await GetPlanAsync(60);

        plan.Tasks.Select(t => t.Id).Should().Equal(1);
        plan.TotalMinutesPlanned.Should().Be(10);
    }

    [Fact]
    public async Task GetDailyPlanAsync_WhenTaskDoesNotFit_SkipsIt()
    {
        _tasks.Seed(CreateTask(1, Priority.High, 90));

        var plan = await GetPlanAsync(60);

        plan.Tasks.Should().BeEmpty();
        plan.TotalMinutesPlanned.Should().Be(0);
    }

    [Fact]
    public async Task GetDailyPlanAsync_WithZeroAvailableMinutes_ReturnsEmptyPlan()
    {
        _tasks.Seed(CreateTask(1, Priority.High, 10));

        var plan = await GetPlanAsync(0);

        plan.Tasks.Should().BeEmpty();
        plan.TotalMinutesAvailable.Should().Be(0);
        plan.TotalMinutesPlanned.Should().Be(0);
    }

    [Fact]
    public async Task GetDailyPlanAsync_MapsPlannedTaskDetails()
    {
        _tasks.Seed(CreateTask(
            7,
            Priority.High,
            25,
            title: "Write docs",
            description: "Document the API",
            projectName: "Retask"));

        var plan = await GetPlanAsync(60);

        var planned = plan.Tasks.Should().ContainSingle().Subject;
        planned.Id.Should().Be(7);
        planned.Title.Should().Be("Write docs");
        planned.Description.Should().Be("Document the API");
        planned.EstimatedMinutes.Should().Be(25);
        planned.Priority.Should().Be(Priority.High);
        planned.ProjectName.Should().Be("Retask");
    }

    [Fact]
    public async Task GetDailyPlanAsync_WhenUserIsNotAuthenticated_ReturnsUnauthenticated()
    {
        _currentUser.UserId = null;

        var result = await _sut.GetDailyPlanAsync(60);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Unauthenticated);
    }

    [Fact]
    public async Task MarkCompletionAsync_WhenTaskDoesNotExist_ReturnsNotFound()
    {
        var result = await _sut.MarkCompletionAsync(new MarkCompletionRequest { TaskItemId = 99, WasCompleted = true });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.TaskNotFound);
        _completions.Completions.Should().BeEmpty();
    }

    [Fact]
    public async Task MarkCompletionAsync_WhenUserIsNotAuthenticated_ReturnsUnauthenticated()
    {
        _currentUser.UserId = null;
        _tasks.Seed(CreateTask(1, Priority.High, 10, ownerId: OwnerId));

        var result = await _sut.MarkCompletionAsync(new MarkCompletionRequest { TaskItemId = 1, WasCompleted = true });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Unauthenticated);
        _completions.Completions.Should().BeEmpty();
    }

    [Fact]
    public async Task MarkCompletionAsync_WhenTaskBelongsToAnotherUser_ReturnsForbidden()
    {
        _currentUser.UserId = 2;
        _tasks.Seed(CreateTask(1, Priority.High, 10, ownerId: OwnerId));

        var result = await _sut.MarkCompletionAsync(new MarkCompletionRequest { TaskItemId = 1, WasCompleted = true });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Forbidden);
        _completions.Completions.Should().BeEmpty();
        _tasks.UpdatedTasks.Should().BeEmpty();
    }

    [Fact]
    public async Task MarkCompletionAsync_WhenCurrentUserIsAdmin_CompletesAnotherUsersTask()
    {
        _currentUser.UserId = 2;
        _currentUser.IsAdmin = true;
        _tasks.Seed(CreateTask(1, Priority.High, 10, ownerId: OwnerId));

        var result = await _sut.MarkCompletionAsync(new MarkCompletionRequest { TaskItemId = 1, WasCompleted = true, Notes = "Approved" });

        result.IsSuccess.Should().BeTrue();
        _completions.Completions.Should().ContainSingle();
        _tasks.UpdatedTasks.Should().ContainSingle();
    }

    [Fact]
    public async Task MarkCompletionAsync_WhenOwnerCompletesTask_UpdatesLastCompletedDateAndStoresCompletion()
    {
        var task = CreateTask(1, Priority.High, 10, ownerId: OwnerId);
        _tasks.Seed(task);
        var before = DateTime.UtcNow.AddSeconds(-1);

        var result = await _sut.MarkCompletionAsync(new MarkCompletionRequest { TaskItemId = 1, WasCompleted = true, Notes = "All done" });

        result.IsSuccess.Should().BeTrue();
        task.LastCompletedDate.Should().NotBeNull();
        task.LastCompletedDate!.Value.Should().BeOnOrAfter(before);
        _tasks.UpdatedTasks.Should().ContainSingle().Which.Should().BeSameAs(task);

        var completion = _completions.Completions.Should().ContainSingle().Subject;
        completion.TaskItemId.Should().Be(1);
        completion.WasCompleted.Should().BeTrue();
        completion.Notes.Should().Be("All done");
        completion.CompletedAt.Should().BeOnOrAfter(before);
    }

    [Fact]
    public async Task MarkCompletionAsync_WhenWasCompletedIsFalse_StoresCompletionWithoutUpdatingTask()
    {
        var previousCompletion = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var task = CreateTask(1, Priority.High, 10, ownerId: OwnerId, lastCompletedDate: previousCompletion);
        _tasks.Seed(task);

        var result = await _sut.MarkCompletionAsync(new MarkCompletionRequest { TaskItemId = 1, WasCompleted = false, Notes = "Blocked" });

        result.IsSuccess.Should().BeTrue();
        task.LastCompletedDate.Should().Be(previousCompletion);
        _tasks.UpdatedTasks.Should().BeEmpty();

        var completion = _completions.Completions.Should().ContainSingle().Subject;
        completion.WasCompleted.Should().BeFalse();
        completion.Notes.Should().Be("Blocked");
    }

    [Fact]
    public async Task GetHistoryAsync_WhenUserIsNotAuthenticated_ReturnsUnauthenticated()
    {
        _currentUser.UserId = null;

        var result = await _sut.GetHistoryAsync(new DateTime(2026, 12, 27));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Unauthenticated);
    }

    [Fact]
    public async Task GetHistoryAsync_ReturnsOnlyCurrentUserCompletionsForRequestedDay()
    {
        await _completions.AddAsync(new TaskCompletion
        {
            TaskItemId = 1,
            TaskItem = new TaskItem { Id = 1, Title = "Write docs", CreatedByUserId = OwnerId },
            CompletedAt = new DateTime(2026, 12, 27, 10, 0, 0, DateTimeKind.Utc),
            WasCompleted = true,
            Notes = "Done"
        });
        await _completions.AddAsync(new TaskCompletion
        {
            TaskItemId = 2,
            TaskItem = new TaskItem { Id = 2, Title = "Other user task", CreatedByUserId = 2 },
            CompletedAt = new DateTime(2026, 12, 27, 11, 0, 0, DateTimeKind.Utc),
            WasCompleted = true
        });
        await _completions.AddAsync(new TaskCompletion
        {
            TaskItemId = 3,
            TaskItem = new TaskItem { Id = 3, Title = "Another day", CreatedByUserId = OwnerId },
            CompletedAt = new DateTime(2026, 12, 26, 10, 0, 0, DateTimeKind.Utc),
            WasCompleted = true
        });

        var result = await _sut.GetHistoryAsync(new DateTime(2026, 12, 27));

        result.IsSuccess.Should().BeTrue();
        var completion = result.Value.Should().ContainSingle().Subject;
        completion.TaskItemId.Should().Be(1);
        completion.TaskTitle.Should().Be("Write docs");
        completion.CompletedAt.Should().Be(new DateTime(2026, 12, 27, 10, 0, 0, DateTimeKind.Utc));
        completion.WasCompleted.Should().BeTrue();
        completion.Notes.Should().Be("Done");
        _completions.LastRequestedDate.Should().Be(new DateTime(2026, 12, 27, 0, 0, 0, DateTimeKind.Utc));
        _completions.LastRequestedDate!.Value.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Fact]
    public async Task GetHistoryAsync_WhenDateIsNull_UsesTodayInUtc()
    {
        var today = DateTime.UtcNow.Date;
        await _completions.AddAsync(new TaskCompletion
        {
            TaskItemId = 1,
            TaskItem = new TaskItem { Id = 1, Title = "Today task", CreatedByUserId = OwnerId },
            CompletedAt = today.AddHours(1),
            WasCompleted = true
        });

        var result = await _sut.GetHistoryAsync(null);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().ContainSingle();
        _completions.LastRequestedDate.Should().Be(today);
        _completions.LastRequestedDate!.Value.Kind.Should().Be(DateTimeKind.Utc);
    }

    private async Task<DTOs.Responses.Plan.PlanResponse> GetPlanAsync(int availableMinutes)
    {
        var result = await _sut.GetDailyPlanAsync(availableMinutes);
        result.IsSuccess.Should().BeTrue();
        return result.Value!;
    }

    private static TaskItem CreateTask(
        int id,
        Priority priority,
        int estimatedMinutes,
        int ownerId = OwnerId,
        string title = "Task",
        string? description = null,
        string projectName = "Inbox",
        bool isActive = true,
        DateTime? lastCompletedDate = null,
        int recurrenceDays = 1)
    {
        return new TaskItem
        {
            Id = id,
            Title = title,
            Description = description,
            EstimatedMinutes = estimatedMinutes,
            Priority = priority,
            RecurrenceDays = recurrenceDays,
            IsActive = isActive,
            LastCompletedDate = lastCompletedDate,
            CreatedByUserId = ownerId,
            Project = new Project { Name = projectName }
        };
    }
}
