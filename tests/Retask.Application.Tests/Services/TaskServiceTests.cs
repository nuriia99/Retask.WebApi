using Retask.Application.DTOs.Requests.Common;
using Retask.Application.DTOs.Requests.Task;
using Retask.Application.Services;
using Retask.Application.Tests.Fakes;
using Retask.Domain.Entities;
using Retask.Domain.Enums;
using Retask.XCutting.HandleErrors;

namespace Retask.Application.Tests.Services;

public class TaskServiceTests
{
    private const int OwnerId = 1;

    private readonly FakeTaskItemRepository _tasks = new();
    private readonly FakeProjectRepository _projects = new();
    private readonly FakeTaskCompletionRepository _completions = new();
    private readonly FakeCurrentUserService _currentUser = new() { UserId = OwnerId };
    private readonly TaskService _sut;

    public TaskServiceTests()
    {
        _sut = new TaskService(_tasks, _projects, _completions, _currentUser);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOnlyCurrentUsersTasks()
    {
        _tasks.Seed(CreateTask(1, OwnerId), CreateTask(2, 2));

        var result = await _sut.GetAllAsync(new PaginationQuery());

        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Select(t => t.Id).Should().Equal(1);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsRequestedPageWithTotalCount()
    {
        _tasks.Seed(CreateTask(1, OwnerId), CreateTask(2, OwnerId), CreateTask(3, OwnerId), CreateTask(4, 2));

        var result = await _sut.GetAllAsync(new PaginationQuery { Page = 2, PageSize = 2 });

        result.IsSuccess.Should().BeTrue();
        var page = result.Value!;
        page.Items.Select(t => t.Id).Should().Equal(3);
        page.Page.Should().Be(2);
        page.PageSize.Should().Be(2);
        page.TotalCount.Should().Be(3);
        page.TotalPages.Should().Be(2);
    }

    [Fact]
    public async Task GetAllAsync_WhenUserIsNotAuthenticated_ReturnsUnauthenticated()
    {
        _currentUser.UserId = null;

        var result = await _sut.GetAllAsync(new PaginationQuery());

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Unauthenticated);
    }

    [Fact]
    public async Task GetByIdAsync_WhenTaskDoesNotExist_ReturnsNotFound()
    {
        var result = await _sut.GetByIdAsync(99);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.TaskNotFound);
    }

    [Fact]
    public async Task GetByIdAsync_WhenTaskBelongsToAnotherUser_ReturnsForbidden()
    {
        _tasks.Seed(CreateTask(1, 2));

        var result = await _sut.GetByIdAsync(1);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Forbidden);
    }

    [Fact]
    public async Task GetByIdAsync_WhenOwned_ReturnsMappedDto()
    {
        _tasks.Seed(CreateTask(1, OwnerId, projectName: "Work"));

        var result = await _sut.GetByIdAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(1);
        result.Value.ProjectName.Should().Be("Work");
    }

    [Fact]
    public async Task GetByProjectIdAsync_WhenProjectIsOwned_ReturnsItsTasks()
    {
        _projects.Seed(CreateProject(5, OwnerId), CreateProject(6, OwnerId));
        _tasks.Seed(
            CreateTask(1, OwnerId, projectId: 5),
            CreateTask(2, OwnerId, projectId: 5),
            CreateTask(3, OwnerId, projectId: 6));

        var result = await _sut.GetByProjectIdAsync(5);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Select(t => t.Id).Should().Equal(1, 2);
    }

    [Fact]
    public async Task GetByProjectIdAsync_WhenProjectDoesNotExist_ReturnsProjectNotFound()
    {
        var result = await _sut.GetByProjectIdAsync(99);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.ProjectNotFound);
    }

    [Fact]
    public async Task GetByProjectIdAsync_WhenProjectBelongsToAnotherUser_ReturnsForbidden()
    {
        _projects.Seed(CreateProject(5, 2));
        _tasks.Seed(CreateTask(1, 2, projectId: 5));

        var result = await _sut.GetByProjectIdAsync(5);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Forbidden);
    }

    [Fact]
    public async Task GetByProjectIdAsync_WhenUserIsNotAuthenticated_ReturnsUnauthenticated()
    {
        _currentUser.UserId = null;

        var result = await _sut.GetByProjectIdAsync(5);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Unauthenticated);
    }

    [Fact]
    public async Task GetCompletionsAsync_WhenTaskDoesNotExist_ReturnsNotFound()
    {
        var result = await _sut.GetCompletionsAsync(99);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.TaskNotFound);
    }

    [Fact]
    public async Task GetCompletionsAsync_WhenTaskBelongsToAnotherUser_ReturnsForbidden()
    {
        _tasks.Seed(CreateTask(1, 2));

        var result = await _sut.GetCompletionsAsync(1);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Forbidden);
    }

    [Fact]
    public async Task GetCompletionsAsync_WhenUserIsNotAuthenticated_ReturnsUnauthenticated()
    {
        _currentUser.UserId = null;

        var result = await _sut.GetCompletionsAsync(1);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Unauthenticated);
    }

    [Fact]
    public async Task GetCompletionsAsync_WhenOwned_ReturnsOnlyTaskCompletionsNewestFirst()
    {
        _tasks.Seed(CreateTask(1, OwnerId));
        await _completions.AddAsync(new TaskCompletion
        {
            TaskItemId = 1,
            CompletedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            WasCompleted = false,
            Notes = "First"
        });
        await _completions.AddAsync(new TaskCompletion
        {
            TaskItemId = 1,
            CompletedAt = new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc),
            WasCompleted = true,
            Notes = "Second"
        });
        await _completions.AddAsync(new TaskCompletion
        {
            TaskItemId = 2,
            CompletedAt = new DateTime(2026, 1, 3, 0, 0, 0, DateTimeKind.Utc),
            WasCompleted = true
        });

        var result = await _sut.GetCompletionsAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Should().HaveCount(2);
        result.Value!.Select(c => c.Notes).Should().Equal("Second", "First");
        var newest = result.Value![0];
        newest.TaskItemId.Should().Be(1);
        newest.WasCompleted.Should().BeTrue();
        newest.CompletedAt.Should().Be(new DateTime(2026, 1, 2, 0, 0, 0, DateTimeKind.Utc));
    }

    [Fact]
    public async Task GetCompletionsAsync_WhenThereAreNoCompletions_ReturnsEmptyList()
    {
        _tasks.Seed(CreateTask(1, OwnerId));

        var result = await _sut.GetCompletionsAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateAsync_AssignsOwnerAndReturnsDto()
    {
        _projects.Seed(CreateProject(5, OwnerId));
        var request = new CreateTaskRequest
        {
            Title = "Write docs",
            Description = "Desc",
            EstimatedMinutes = 25,
            RecurrenceDays = 3,
            Priority = Priority.High,
            ProjectId = 5
        };

        var result = await _sut.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Title.Should().Be("Write docs");
        result.Value.EstimatedMinutes.Should().Be(25);
        result.Value.Priority.Should().Be(Priority.High);
        result.Value.ProjectName.Should().Be("Project 5");
        var created = _tasks.Tasks.Should().ContainSingle().Subject;
        created.CreatedByUserId.Should().Be(OwnerId);
        created.ProjectId.Should().Be(5);
    }

    [Fact]
    public async Task CreateAsync_WhenProjectDoesNotExist_ReturnsProjectNotFound()
    {
        var result = await _sut.CreateAsync(new CreateTaskRequest
        {
            Title = "Task",
            EstimatedMinutes = 10,
            RecurrenceDays = 1,
            Priority = Priority.Medium,
            ProjectId = 99
        });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.ProjectNotFound);
        _tasks.Tasks.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateAsync_WhenProjectBelongsToAnotherUser_ReturnsForbidden()
    {
        _projects.Seed(CreateProject(5, 2));

        var result = await _sut.CreateAsync(new CreateTaskRequest
        {
            Title = "Task",
            EstimatedMinutes = 10,
            RecurrenceDays = 1,
            Priority = Priority.Medium,
            ProjectId = 5
        });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Forbidden);
        _tasks.Tasks.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateAsync_WhenCurrentUserIsAdmin_AllowsAnotherUsersProject()
    {
        _currentUser.UserId = 2;
        _currentUser.IsAdmin = true;
        _projects.Seed(CreateProject(5, OwnerId));

        var result = await _sut.CreateAsync(new CreateTaskRequest
        {
            Title = "Task",
            EstimatedMinutes = 10,
            RecurrenceDays = 1,
            Priority = Priority.Medium,
            ProjectId = 5
        });

        result.IsSuccess.Should().BeTrue();
        _tasks.Tasks.Should().ContainSingle();
    }

    [Fact]
    public async Task CreateAsync_WhenUserIsNotAuthenticated_ReturnsUnauthenticated()
    {
        _currentUser.UserId = null;
        _projects.Seed(CreateProject(5, OwnerId));

        var result = await _sut.CreateAsync(new CreateTaskRequest
        {
            Title = "Task",
            EstimatedMinutes = 10,
            RecurrenceDays = 1,
            Priority = Priority.Medium,
            ProjectId = 5
        });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Unauthenticated);
    }

    [Fact]
    public async Task UpdateAsync_WhenTaskDoesNotExist_ReturnsNotFound()
    {
        var result = await _sut.UpdateAsync(99, CreateUpdateRequest());

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.TaskNotFound);
    }

    [Fact]
    public async Task UpdateAsync_WhenTaskBelongsToAnotherUser_ReturnsForbidden()
    {
        var task = CreateTask(1, 2);
        _tasks.Seed(task);
        _projects.Seed(CreateProject(5, 2));

        var result = await _sut.UpdateAsync(1, CreateUpdateRequest());

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Forbidden);
        task.Title.Should().Be("Task");
        _tasks.UpdatedTasks.Should().BeEmpty();
    }

    [Fact]
    public async Task UpdateAsync_WhenOwned_UpdatesTaskAndReturnsSuccess()
    {
        _projects.Seed(CreateProject(5, OwnerId));
        var task = CreateTask(1, OwnerId, projectId: 5);
        _tasks.Seed(task);

        var result = await _sut.UpdateAsync(1, CreateUpdateRequest("Updated"));

        result.IsSuccess.Should().BeTrue();
        task.Title.Should().Be("Updated");
        task.IsActive.Should().BeFalse();
        _tasks.UpdatedTasks.Should().ContainSingle().Which.Should().BeSameAs(task);
    }

    [Fact]
    public async Task UpdateAsync_WhenTargetProjectDoesNotExist_ReturnsProjectNotFound()
    {
        var task = CreateTask(1, OwnerId, projectId: 5);
        _tasks.Seed(task);

        var result = await _sut.UpdateAsync(1, CreateUpdateRequest(projectId: 99));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.ProjectNotFound);
        task.Title.Should().Be("Task");
        _tasks.UpdatedTasks.Should().BeEmpty();
    }

    [Fact]
    public async Task UpdateAsync_WhenTargetProjectBelongsToAnotherUser_ReturnsForbidden()
    {
        _projects.Seed(CreateProject(5, OwnerId), CreateProject(6, 2));
        var task = CreateTask(1, OwnerId, projectId: 5);
        _tasks.Seed(task);

        var result = await _sut.UpdateAsync(1, CreateUpdateRequest(projectId: 6));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Forbidden);
        task.ProjectId.Should().Be(5);
        _tasks.UpdatedTasks.Should().BeEmpty();
    }

    [Fact]
    public async Task DeleteAsync_WhenTaskDoesNotExist_ReturnsNotFound()
    {
        var result = await _sut.DeleteAsync(99);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.TaskNotFound);
    }

    [Fact]
    public async Task DeleteAsync_WhenTaskBelongsToAnotherUser_ReturnsForbidden()
    {
        _tasks.Seed(CreateTask(1, 2));

        var result = await _sut.DeleteAsync(1);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Forbidden);
        _tasks.Tasks.Should().ContainSingle();
    }

    [Fact]
    public async Task DeleteAsync_WhenOwned_DeletesTaskAndReturnsSuccess()
    {
        _tasks.Seed(CreateTask(1, OwnerId));

        var result = await _sut.DeleteAsync(1);

        result.IsSuccess.Should().BeTrue();
        _tasks.Tasks.Should().BeEmpty();
    }

    private static UpdateTaskRequest CreateUpdateRequest(string title = "Updated", int projectId = 5)
    {
        return new UpdateTaskRequest
        {
            Title = title,
            Description = "Updated description",
            EstimatedMinutes = 45,
            RecurrenceDays = 7,
            Priority = Priority.Low,
            ProjectId = projectId,
            IsActive = false
        };
    }

    private static Project CreateProject(int id, int ownerId)
    {
        return new Project { Id = id, Name = $"Project {id}", CreatedByUserId = ownerId };
    }

    private static TaskItem CreateTask(int id, int ownerId, int projectId = 1, string projectName = "Inbox")
    {
        return new TaskItem
        {
            Id = id,
            Title = "Task",
            EstimatedMinutes = 10,
            RecurrenceDays = 1,
            Priority = Priority.Medium,
            ProjectId = projectId,
            CreatedByUserId = ownerId,
            Project = new Project { Id = projectId, Name = projectName }
        };
    }
}
