using System.Net;
using System.Text;
using System.Text.Json;
using Retask.Web.Models;
using Retask.Web.Services;
using Retask.Web.Tests.Fakes;

namespace Retask.Web.Tests.Services;

public class ApiClientTests
{
    private const string ValidSecret = "Password123";
    private const string WrongSecret = "WrongPassword";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly BffTokenStore _tokenStore = new();

    [Fact]
    public async Task LoginAsync_WhenApiReturnsTokens_ReturnsSuccess()
    {
        var handler = new StubHttpMessageHandler(JsonResponse(new AuthResultDto(
            7, "demo", "demo@example.com", "access-token", "refresh-token")));
        var (client, _) = ApiClientFactory.Create(handler, _tokenStore, authenticate: false);

        var result = await client.LoginAsync(new LoginForm { Email = "demo@example.com", Password = ValidSecret });

        result.IsSuccess.Should().BeTrue();
        result.Value!.Token.Should().Be("access-token");
        result.Value.RefreshToken.Should().Be("refresh-token");
        handler.Methods.Should().Equal("POST");
        handler.Uris.Should().Equal("http://localhost/api/auth/login");
        handler.Authorizations.Should().Equal((string?)null);
    }

    [Fact]
    public async Task LoginAsync_WhenApiReturnsProblemDetails_ReturnsFailure()
    {
        var handler = new StubHttpMessageHandler(ProblemResponse(
            HttpStatusCode.Unauthorized,
            "Invalid email or password.",
            "auth.invalid_credentials"));
        var (client, _) = ApiClientFactory.Create(handler, _tokenStore, authenticate: false);

        var result = await client.LoginAsync(new LoginForm { Email = "demo@example.com", Password = WrongSecret });

        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("auth.invalid_credentials");
        result.Error.GetMessage().Should().Be("Invalid email or password.");
    }

    [Fact]
    public async Task GetProjectsAsync_WhenNotAuthenticated_ReturnsFailureWithoutSendingRequest()
    {
        var handler = new StubHttpMessageHandler();
        var (client, _) = ApiClientFactory.Create(handler, _tokenStore, authenticate: false);

        var result = await client.GetProjectsAsync(1, 10);

        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("auth.session_expired");
        handler.Uris.Should().BeEmpty();
    }

    [Fact]
    public async Task GetProjectsAsync_UsesAccessTokenAndParsesPage()
    {
        var page = new PagedResultDto<ProjectDto>(
            [new ProjectDto(1, "Inbox", "Default", DateTime.UtcNow)],
            1,
            10,
            1,
            1);
        var handler = new StubHttpMessageHandler(JsonResponse(page));
        var (client, _) = ApiClientFactory.Create(handler, _tokenStore);

        var result = await client.GetProjectsAsync(1, 10);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Should().ContainSingle().Which.Name.Should().Be("Inbox");
        handler.Uris.Should().Equal("http://localhost/api/projects?page=1&pageSize=10");
        handler.Authorizations.Should().Equal("Bearer access-1");
    }

    [Fact]
    public async Task GetProjectsAsync_WhenAccessTokenExpires_RefreshesTokenAndRetries()
    {
        var page = new PagedResultDto<ProjectDto>([], 1, 10, 0, 0);
        var handler = new StubHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.Unauthorized),
            JsonResponse(new AuthResultDto(1, "demo", "demo@example.com", "access-2", "refresh-2")),
            JsonResponse(page));
        var (client, sessionId) = ApiClientFactory.Create(handler, _tokenStore);

        var result = await client.GetProjectsAsync(1, 10);

        result.IsSuccess.Should().BeTrue();
        handler.Uris.Should().Equal(
            "http://localhost/api/projects?page=1&pageSize=10",
            "http://localhost/api/auth/refresh",
            "http://localhost/api/projects?page=1&pageSize=10");
        handler.Authorizations.Should().Equal("Bearer access-1", null, "Bearer access-2");
        _tokenStore.TryGet(sessionId!, out var tokens).Should().BeTrue();
        tokens.AccessToken.Should().Be("access-2");
        tokens.RefreshToken.Should().Be("refresh-2");
    }

    [Fact]
    public async Task GetProjectsAsync_WhenRefreshFails_RemovesSessionAndReturnsFailure()
    {
        var handler = new StubHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.Unauthorized),
            ProblemResponse(HttpStatusCode.Unauthorized, "Refresh token is invalid or expired.", "auth.invalid_refresh_token"));
        var (client, sessionId) = ApiClientFactory.Create(handler, _tokenStore);

        var result = await client.GetProjectsAsync(1, 10);

        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("auth.invalid_refresh_token");
        _tokenStore.TryGet(sessionId!, out _).Should().BeFalse();
        handler.Uris.Should().HaveCount(2);
    }

    [Fact]
    public async Task DeleteProjectAsync_WhenNoContent_ReturnsSuccess()
    {
        var handler = new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.NoContent));
        var (client, _) = ApiClientFactory.Create(handler, _tokenStore);

        var result = await client.DeleteProjectAsync(5);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeTrue();
        handler.Methods.Should().Equal("DELETE");
        handler.Uris.Should().Equal("http://localhost/api/projects/5");
    }

    [Fact]
    public async Task UpdateProjectAsync_SendsPutRequest()
    {
        var handler = new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.NoContent));
        var (client, _) = ApiClientFactory.Create(handler, _tokenStore);

        var result = await client.UpdateProjectAsync(5, new CreateProjectForm
        {
            Name = "Renamed",
            Description = "New description"
        });

        result.IsSuccess.Should().BeTrue();
        handler.Methods.Should().Equal("PUT");
        handler.Uris.Should().Equal("http://localhost/api/projects/5");
        handler.Bodies[0].Should().Contain("\"name\":\"Renamed\"").And.Contain("\"description\":\"New description\"");
    }

    [Fact]
    public async Task UpdateTaskAsync_SendsPutRequestWithActiveFlag()
    {
        var handler = new StubHttpMessageHandler(new HttpResponseMessage(HttpStatusCode.NoContent));
        var (client, _) = ApiClientFactory.Create(handler, _tokenStore);

        var result = await client.UpdateTaskAsync(7, new UpdateTaskForm
        {
            Title = "Updated",
            Description = "Desc",
            EstimatedMinutes = 25,
            RecurrenceDays = 3,
            Priority = Priority.High,
            ProjectId = 2,
            IsActive = false
        });

        result.IsSuccess.Should().BeTrue();
        handler.Methods.Should().Equal("PUT");
        handler.Uris.Should().Equal("http://localhost/api/tasks/7");
        handler.Bodies[0].Should().Contain("\"title\":\"Updated\"").And.Contain("\"isActive\":false");
    }

    [Fact]
    public async Task GetHistoryAsync_WithDate_FormatsQueryString()
    {
        var handler = new StubHttpMessageHandler(JsonResponse(new List<DailyCompletionDto>()));
        var (client, _) = ApiClientFactory.Create(handler, _tokenStore);

        var result = await client.GetHistoryAsync(new DateOnly(2026, 12, 27));

        result.IsSuccess.Should().BeTrue();
        handler.Uris.Should().Equal("http://localhost/api/plan/history?date=2026-12-27");
    }

    private static HttpResponseMessage JsonResponse<T>(T value, HttpStatusCode status = HttpStatusCode.OK)
    {
        var json = JsonSerializer.Serialize(value, JsonOptions);
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };
    }

    private static HttpResponseMessage ProblemResponse(HttpStatusCode status, string detail, string code)
    {
        var error = new ApiError("Error", detail, (int)status, code, null);
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(JsonSerializer.Serialize(error, JsonOptions), Encoding.UTF8, "application/problem+json")
        };
    }
}
