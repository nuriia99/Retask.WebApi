using System.ComponentModel.DataAnnotations;
using Retask.Application.DTOs.Requests.Auth;
using Retask.Application.DTOs.Requests.Common;
using Retask.Application.DTOs.Requests.Plan;
using Retask.Application.DTOs.Requests.Project;
using Retask.Application.DTOs.Requests.Task;
using Retask.Domain.Enums;

namespace Retask.Application.Tests.Validation;

public class RequestValidationTests
{
    private const string ValidSecret = "Password123";
    private const string ShortSecret = "short";
    private const string NewValidSecret = "NewSecret123";

    public static TheoryData<object> ValidRequests => new()
    {
        new LoginRequest { Email = "demo@example.com", Password = ValidSecret },
        new RegisterRequest { Username = "demo", Email = "demo@example.com", Password = ValidSecret },
        new RefreshTokenRequest { RefreshToken = "refresh-token" },
        new LogoutRequest { RefreshToken = "refresh-token" },
        new ChangePasswordRequest { CurrentPassword = ValidSecret, NewPassword = NewValidSecret },
        new CreateProjectRequest { Name = "Project", Description = "Description" },
        new UpdateProjectRequest { Name = "Project", Description = null },
        new CreateTaskRequest
        {
            Title = "Task",
            Description = "Description",
            EstimatedMinutes = 30,
            RecurrenceDays = 1,
            Priority = Priority.High,
            ProjectId = 1
        },
        new UpdateTaskRequest
        {
            Title = "Task",
            Description = null,
            EstimatedMinutes = 30,
            RecurrenceDays = 7,
            Priority = Priority.Low,
            ProjectId = 1,
            IsActive = true
        },
        new PlanRequest { AvailableMinutes = 60 },
        new PaginationQuery(),
        new PaginationQuery { Page = 3, PageSize = 100 },
        new MarkCompletionRequest { TaskItemId = 1, WasCompleted = true, Notes = "Notes" }
    };

    public static TheoryData<object, string> InvalidRequests => new()
    {
        { new LoginRequest { Email = "not-an-email", Password = ValidSecret }, "Email" },
        { new LoginRequest { Email = "demo@example.com", Password = string.Empty }, "Password" },
        { new RegisterRequest { Username = string.Empty, Email = "demo@example.com", Password = ValidSecret }, "Username" },
        { new RegisterRequest { Username = "demo", Email = "not-an-email", Password = ValidSecret }, "Email" },
        { new RegisterRequest { Username = "demo", Email = "demo@example.com", Password = ShortSecret }, "Password" },
        { new RefreshTokenRequest { RefreshToken = string.Empty }, "RefreshToken" },
        { new LogoutRequest { RefreshToken = string.Empty }, "RefreshToken" },
        { new ChangePasswordRequest { CurrentPassword = string.Empty, NewPassword = NewValidSecret }, "CurrentPassword" },
        { new ChangePasswordRequest { CurrentPassword = ValidSecret, NewPassword = ShortSecret }, "NewPassword" },
        { new CreateProjectRequest { Name = string.Empty }, "Name" },
        { new CreateProjectRequest { Name = "Project", Description = new string('x', 1001) }, "Description" },
        { new UpdateProjectRequest { Name = string.Empty }, "Name" },
        { new CreateTaskRequest { Title = string.Empty, EstimatedMinutes = 30, RecurrenceDays = 1, Priority = Priority.High, ProjectId = 1 }, "Title" },
        { new CreateTaskRequest { Title = "Task", EstimatedMinutes = 0, RecurrenceDays = 1, Priority = Priority.High, ProjectId = 1 }, "EstimatedMinutes" },
        { new CreateTaskRequest { Title = "Task", EstimatedMinutes = 30, RecurrenceDays = 0, Priority = Priority.High, ProjectId = 1 }, "RecurrenceDays" },
        { new CreateTaskRequest { Title = "Task", EstimatedMinutes = 30, RecurrenceDays = 1, Priority = (Priority)99, ProjectId = 1 }, "Priority" },
        { new CreateTaskRequest { Title = "Task", EstimatedMinutes = 30, RecurrenceDays = 1, Priority = Priority.High, ProjectId = 0 }, "ProjectId" },
        { new UpdateTaskRequest { Title = "Task", EstimatedMinutes = 1441, RecurrenceDays = 1, Priority = Priority.High, ProjectId = 1, IsActive = true }, "EstimatedMinutes" },
        { new PlanRequest { AvailableMinutes = -1 }, "AvailableMinutes" },
        { new PaginationQuery { Page = 0 }, "Page" },
        { new PaginationQuery { PageSize = 0 }, "PageSize" },
        { new PaginationQuery { PageSize = 101 }, "PageSize" },
        { new MarkCompletionRequest { TaskItemId = 0, WasCompleted = true }, "TaskItemId" },
        { new MarkCompletionRequest { TaskItemId = 1, WasCompleted = true, Notes = new string('x', 1001) }, "Notes" }
    };

    [Theory]
    [MemberData(nameof(ValidRequests))]
    public void ValidRequest_HasNoValidationErrors(object request)
    {
        Validate(request).Should().BeEmpty();
    }

    [Theory]
    [MemberData(nameof(InvalidRequests))]
    public void InvalidRequest_FailsValidationForExpectedMember(object request, string memberName)
    {
        var results = Validate(request);

        results.Should().NotBeEmpty();
        results.SelectMany(r => r.MemberNames).Should().Contain(memberName);
    }

    private static List<ValidationResult> Validate(object instance)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(instance, new ValidationContext(instance), results, validateAllProperties: true);
        return results;
    }
}
