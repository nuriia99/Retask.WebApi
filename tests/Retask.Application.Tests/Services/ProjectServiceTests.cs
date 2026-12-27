using Retask.Application.DTOs.Requests.Common;
using Retask.Application.DTOs.Requests.Project;
using Retask.Application.Services;
using Retask.Application.Tests.Fakes;
using Retask.Domain.Entities;
using Retask.XCutting.HandleErrors;

namespace Retask.Application.Tests.Services;

public class ProjectServiceTests
{
    private const int OwnerId = 1;

    private readonly FakeProjectRepository _projects = new();
    private readonly FakeCurrentUserService _currentUser = new() { UserId = OwnerId };
    private readonly ProjectService _sut;

    public ProjectServiceTests()
    {
        _sut = new ProjectService(_projects, _currentUser);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOnlyCurrentUsersProjects()
    {
        _projects.Seed(CreateProject(1, OwnerId, "Mine"), CreateProject(2, 2, "Other"));

        var result = await _sut.GetAllAsync(new PaginationQuery());

        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Select(p => p.Id).Should().Equal(1);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsRequestedPageWithTotalCount()
    {
        _projects.Seed(
            CreateProject(1, OwnerId, "One"),
            CreateProject(2, OwnerId, "Two"),
            CreateProject(3, OwnerId, "Three"),
            CreateProject(4, 2, "Other"));

        var result = await _sut.GetAllAsync(new PaginationQuery { Page = 2, PageSize = 2 });

        result.IsSuccess.Should().BeTrue();
        var page = result.Value!;
        page.Items.Select(p => p.Id).Should().Equal(3);
        page.Page.Should().Be(2);
        page.PageSize.Should().Be(2);
        page.TotalCount.Should().Be(3);
        page.TotalPages.Should().Be(2);
    }

    [Fact]
    public async Task GetAllAsync_WhenNoProjects_ReturnsEmptyPage()
    {
        var result = await _sut.GetAllAsync(new PaginationQuery());

        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Should().BeEmpty();
        result.Value.TotalCount.Should().Be(0);
        result.Value.TotalPages.Should().Be(0);
    }

    [Fact]
    public async Task GetByIdAsync_PropagatesCancellationToken()
    {
        using var cts = new CancellationTokenSource();

        await _sut.GetByIdAsync(1, cts.Token);

        _projects.LastGetByIdToken.Should().Be(cts.Token);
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
    public async Task CreateAsync_WhenUserIsNotAuthenticated_ReturnsUnauthenticated()
    {
        _currentUser.UserId = null;

        var result = await _sut.CreateAsync(new CreateProjectRequest { Name = "Home" });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Unauthenticated);
        _projects.Projects.Should().BeEmpty();
    }

    [Fact]
    public async Task GetByIdAsync_WhenProjectDoesNotExist_ReturnsNotFound()
    {
        var result = await _sut.GetByIdAsync(99);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.ProjectNotFound);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProjectBelongsToAnotherUser_ReturnsForbidden()
    {
        _projects.Seed(CreateProject(1, 2, "Other"));

        var result = await _sut.GetByIdAsync(1);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Forbidden);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCurrentUserIsAdmin_ReturnsProject()
    {
        _currentUser.UserId = 2;
        _currentUser.IsAdmin = true;
        _projects.Seed(CreateProject(1, OwnerId, "Mine"));

        var result = await _sut.GetByIdAsync(1);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Mine");
    }

    [Fact]
    public async Task CreateAsync_AssignsCurrentUserAsOwnerAndReturnsDto()
    {
        var result = await _sut.CreateAsync(new CreateProjectRequest { Name = "Home", Description = "Chores" });

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Home");
        result.Value.Description.Should().Be("Chores");
        _projects.Projects.Should().ContainSingle().Which.CreatedByUserId.Should().Be(OwnerId);
    }

    [Fact]
    public async Task UpdateAsync_WhenProjectDoesNotExist_ReturnsNotFound()
    {
        var result = await _sut.UpdateAsync(99, new UpdateProjectRequest { Name = "Name" });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.ProjectNotFound);
    }

    [Fact]
    public async Task UpdateAsync_WhenProjectBelongsToAnotherUser_ReturnsForbidden()
    {
        var project = CreateProject(1, 2, "Other");
        _projects.Seed(project);

        var result = await _sut.UpdateAsync(1, new UpdateProjectRequest { Name = "Hacked" });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Forbidden);
        project.Name.Should().Be("Other");
        _projects.UpdatedProjects.Should().BeEmpty();
    }

    [Fact]
    public async Task UpdateAsync_WhenOwned_UpdatesProjectAndReturnsSuccess()
    {
        _projects.Seed(CreateProject(1, OwnerId, "Old", "Old description"));

        var result = await _sut.UpdateAsync(1, new UpdateProjectRequest { Name = "New", Description = "New description" });

        result.IsSuccess.Should().BeTrue();
        var updated = _projects.UpdatedProjects.Should().ContainSingle().Subject;
        updated.Name.Should().Be("New");
        updated.Description.Should().Be("New description");
    }

    [Fact]
    public async Task DeleteAsync_WhenProjectDoesNotExist_ReturnsNotFound()
    {
        var result = await _sut.DeleteAsync(99);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.ProjectNotFound);
    }

    [Fact]
    public async Task DeleteAsync_WhenProjectBelongsToAnotherUser_ReturnsForbidden()
    {
        _projects.Seed(CreateProject(1, 2, "Other"));

        var result = await _sut.DeleteAsync(1);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Forbidden);
        _projects.Projects.Should().ContainSingle();
    }

    [Fact]
    public async Task DeleteAsync_WhenOwned_DeletesProjectAndReturnsSuccess()
    {
        _projects.Seed(CreateProject(1, OwnerId, "Mine"));

        var result = await _sut.DeleteAsync(1);

        result.IsSuccess.Should().BeTrue();
        _projects.Projects.Should().BeEmpty();
    }

    private static Project CreateProject(int id, int ownerId, string name, string? description = null)
    {
        return new Project
        {
            Id = id,
            Name = name,
            Description = description,
            CreatedByUserId = ownerId
        };
    }
}
