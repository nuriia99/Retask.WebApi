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
    private readonly FakeCurrentUserService _currentUser = new() { UserId = OwnerId };
    private readonly TaskService _sut;

    public TaskServiceTests()
    {
        _sut = new TaskService(_tasks, _currentUser);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOnlyCurrentUsersTasks()
    {
        _tasks.Seed(CreateTask(1, OwnerId), CreateTask(2, 2));

        var tasks = await _sut.GetAllAsync();

        tasks.Select(t => t.Id).Should().Equal(1);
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
    public async Task GetByProjectIdAsync_ReturnsOnlyTasksVisibleToCurrentUser()
    {
        _tasks.Seed(
            CreateTask(1, OwnerId, projectId: 5),
            CreateTask(2, 2, projectId: 5),
            CreateTask(3, OwnerId, projectId: 6));

        var tasks = await _sut.GetByProjectIdAsync(5);

        tasks.Select(t => t.Id).Should().Equal(1);
    }

    [Fact]
    public async Task CreateAsync_AssignsOwnerAndReturnsDto()
    {
        var request = new CreateTaskRequest { Title = "Write docs", Description = "Desc", EstimatedMinutes = 25, RecurrenceDays = 3, Priority = Priority.High, ProjectId = 5 };

        var result = await _sut.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Title.Should().Be("Write docs");
        result.Value.EstimatedMinutes.Should().Be(25);
        result.Value.Priority.Should().Be(Priority.High);
        var created = _tasks.Tasks.Should().ContainSingle().Subject;
        created.CreatedByUserId.Should().Be(OwnerId);
        created.ProjectId.Should().Be(5);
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

        var result = await _sut.UpdateAsync(1, CreateUpdateRequest("Hacked"));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Forbidden);
        task.Title.Should().Be("Task");
        _tasks.UpdatedTasks.Should().BeEmpty();
    }

    [Fact]
    public async Task UpdateAsync_WhenOwned_UpdatesTaskAndReturnsSuccess()
    {
        var task = CreateTask(1, OwnerId);
        _tasks.Seed(task);

        var result = await _sut.UpdateAsync(1, CreateUpdateRequest("Updated"));

        result.IsSuccess.Should().BeTrue();
        task.Title.Should().Be("Updated");
        task.IsActive.Should().BeFalse();
        _tasks.UpdatedTasks.Should().ContainSingle().Which.Should().BeSameAs(task);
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

    private static UpdateTaskRequest CreateUpdateRequest(string title = "Updated")
    {
        return new UpdateTaskRequest { Title = title, Description = "Updated description", EstimatedMinutes = 45, RecurrenceDays = 7, Priority = Priority.Low, ProjectId = 5, IsActive = false };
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
