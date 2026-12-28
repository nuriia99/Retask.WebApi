using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;
using Retask.Web.Models;

namespace Retask.Web.Services;

public sealed class ApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _http;
    private readonly BffTokenStore _tokenStore;
    private readonly AuthenticationStateProvider _authStateProvider;

    public ApiClient(HttpClient http, BffTokenStore tokenStore, AuthenticationStateProvider authStateProvider)
    {
        _http = http;
        _tokenStore = tokenStore;
        _authStateProvider = authStateProvider;
    }

    public Task<ApiResult<AuthResultDto>> LoginAsync(LoginForm form, CancellationToken cancellationToken = default)
    {
        return SendAnonymousAsync<AuthResultDto>(HttpMethod.Post, "api/auth/login", form, cancellationToken);
    }

    public Task<ApiResult<AuthResultDto>> RegisterAsync(RegisterForm form, CancellationToken cancellationToken = default)
    {
        return SendAnonymousAsync<AuthResultDto>(HttpMethod.Post, "api/auth/register", form, cancellationToken);
    }

    public Task<ApiResult<bool>> LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        return SendAnonymousNoContentAsync(HttpMethod.Post, "api/auth/logout", new RefreshTokenDto(refreshToken), cancellationToken);
    }

    public Task<ApiResult<PagedResultDto<ProjectDto>>> GetProjectsAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return SendAuthorizedAsync<PagedResultDto<ProjectDto>>(
            HttpMethod.Get,
            $"api/projects?page={page}&pageSize={pageSize}",
            null,
            cancellationToken);
    }

    public Task<ApiResult<ProjectDto>> CreateProjectAsync(CreateProjectForm form, CancellationToken cancellationToken = default)
    {
        return SendAuthorizedAsync<ProjectDto>(HttpMethod.Post, "api/projects", form, cancellationToken);
    }

    public Task<ApiResult<bool>> UpdateProjectAsync(int id, CreateProjectForm form, CancellationToken cancellationToken = default)
    {
        return SendAuthorizedNoContentAsync(HttpMethod.Put, $"api/projects/{id}", form, cancellationToken);
    }

    public Task<ApiResult<bool>> DeleteProjectAsync(int id, CancellationToken cancellationToken = default)
    {
        return SendAuthorizedNoContentAsync(HttpMethod.Delete, $"api/projects/{id}", null, cancellationToken);
    }

    public Task<ApiResult<PagedResultDto<TaskDto>>> GetTasksAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        return SendAuthorizedAsync<PagedResultDto<TaskDto>>(
            HttpMethod.Get,
            $"api/tasks?page={page}&pageSize={pageSize}",
            null,
            cancellationToken);
    }

    public Task<ApiResult<TaskDto>> CreateTaskAsync(CreateTaskForm form, CancellationToken cancellationToken = default)
    {
        return SendAuthorizedAsync<TaskDto>(HttpMethod.Post, "api/tasks", form, cancellationToken);
    }

    public Task<ApiResult<bool>> UpdateTaskAsync(int id, UpdateTaskForm form, CancellationToken cancellationToken = default)
    {
        return SendAuthorizedNoContentAsync(HttpMethod.Put, $"api/tasks/{id}", form, cancellationToken);
    }

    public Task<ApiResult<bool>> DeleteTaskAsync(int id, CancellationToken cancellationToken = default)
    {
        return SendAuthorizedNoContentAsync(HttpMethod.Delete, $"api/tasks/{id}", null, cancellationToken);
    }

    public Task<ApiResult<PlanResponseDto>> GetPlanAsync(int availableMinutes, CancellationToken cancellationToken = default)
    {
        return SendAuthorizedAsync<PlanResponseDto>(
            HttpMethod.Post,
            "api/plan",
            new PlanRequestDto(availableMinutes),
            cancellationToken);
    }

    public Task<ApiResult<bool>> MarkCompletionAsync(MarkCompletionRequestDto request, CancellationToken cancellationToken = default)
    {
        return SendAuthorizedNoContentAsync(HttpMethod.Post, "api/plan/complete", request, cancellationToken);
    }

    public Task<ApiResult<List<DailyCompletionDto>>> GetHistoryAsync(DateOnly? date, CancellationToken cancellationToken = default)
    {
        var path = date is null
            ? "api/plan/history"
            : $"api/plan/history?date={date.Value:yyyy-MM-dd}";

        return SendAuthorizedAsync<List<DailyCompletionDto>>(HttpMethod.Get, path, null, cancellationToken);
    }

    public Task<ApiResult<bool>> ChangePasswordAsync(ChangePasswordForm form, CancellationToken cancellationToken = default)
    {
        return SendAuthorizedNoContentAsync(HttpMethod.Put, "api/auth/password", form, cancellationToken);
    }

    private async Task<ApiResult<T>> SendAuthorizedAsync<T>(HttpMethod method, string path, object? body, CancellationToken cancellationToken)
    {
        var (response, error) = await SendAuthorizedCoreAsync(method, path, body, cancellationToken);
        if (response is null)
        {
            return ApiResult<T>.Failure(error!);
        }

        using (response)
        {
            return await ParseAsync<T>(response, cancellationToken);
        }
    }

    private async Task<ApiResult<bool>> SendAuthorizedNoContentAsync(HttpMethod method, string path, object? body, CancellationToken cancellationToken)
    {
        var (response, error) = await SendAuthorizedCoreAsync(method, path, body, cancellationToken);
        if (response is null)
        {
            return ApiResult<bool>.Failure(error!);
        }

        using (response)
        {
            return await ParseNoContentAsync(response, cancellationToken);
        }
    }

    private async Task<(HttpResponseMessage? Response, ApiError? Error)> SendAuthorizedCoreAsync(
        HttpMethod method,
        string path,
        object? body,
        CancellationToken cancellationToken)
    {
        var session = await GetSessionAsync();
        if (session is null)
        {
            return (null, UnauthorizedError());
        }

        var (sessionId, tokens) = session.Value;
        var response = await SendAsync(method, path, body, tokens.AccessToken, cancellationToken);
        if (response.StatusCode != HttpStatusCode.Unauthorized)
        {
            return (response, null);
        }

        response.Dispose();

        var refreshed = await SendAnonymousAsync<AuthResultDto>(
            HttpMethod.Post,
            "api/auth/refresh",
            new RefreshTokenDto(tokens.RefreshToken),
            cancellationToken);

        if (!refreshed.IsSuccess)
        {
            _tokenStore.Remove(sessionId);
            return (null, refreshed.Error);
        }

        var newTokens = new BffTokens(refreshed.Value!.Token, refreshed.Value.RefreshToken);
        _tokenStore.Update(sessionId, newTokens);
        var retry = await SendAsync(method, path, body, newTokens.AccessToken, cancellationToken);
        return (retry, null);
    }

    private async Task<ApiResult<T>> SendAnonymousAsync<T>(HttpMethod method, string path, object? body, CancellationToken cancellationToken)
    {
        using var response = await SendAsync(method, path, body, null, cancellationToken);
        return await ParseAsync<T>(response, cancellationToken);
    }

    private async Task<ApiResult<bool>> SendAnonymousNoContentAsync(HttpMethod method, string path, object? body, CancellationToken cancellationToken)
    {
        using var response = await SendAsync(method, path, body, null, cancellationToken);
        return await ParseNoContentAsync(response, cancellationToken);
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string path,
        object? body,
        string? accessToken,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body, options: JsonOptions);
        }

        if (accessToken is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        return await _http.SendAsync(request, cancellationToken);
    }

    private async Task<(string SessionId, BffTokens Tokens)?> GetSessionAsync()
    {
        var state = await _authStateProvider.GetAuthenticationStateAsync();
        var sessionId = state.User.FindFirst(BffClaimTypes.SessionId)?.Value;
        if (sessionId is null || !_tokenStore.TryGet(sessionId, out var tokens))
        {
            return null;
        }

        return (sessionId, tokens);
    }

    private static async Task<ApiResult<T>> ParseAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<T>.Failure(await ReadErrorAsync(response, cancellationToken));
        }

        var value = await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
        return value is null
            ? ApiResult<T>.Failure(new ApiError("Invalid response", "The server returned an empty body.", (int)response.StatusCode, null, null))
            : ApiResult<T>.Success(value);
    }

    private static async Task<ApiResult<bool>> ParseNoContentAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            return ApiResult<bool>.Failure(await ReadErrorAsync(response, cancellationToken));
        }

        return ApiResult<bool>.Success(true);
    }

    private static async Task<ApiError> ReadErrorAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            var error = await response.Content.ReadFromJsonAsync<ApiError>(JsonOptions, cancellationToken);
            if (error is not null)
            {
                return error;
            }
        }
        catch (JsonException)
        {
        }
        catch (NotSupportedException)
        {
        }

        return new ApiError(
            "Request failed",
            $"The server returned {(int)response.StatusCode}.",
            (int)response.StatusCode,
            null,
            null);
    }

    private static ApiError UnauthorizedError()
    {
        return new ApiError(
            "Session expired",
            "Your session has expired. Please sign in again.",
            401,
            "auth.session_expired",
            null);
    }
}
