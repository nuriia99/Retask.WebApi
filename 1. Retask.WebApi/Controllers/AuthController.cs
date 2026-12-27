using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Retask.Application.DTOs.Requests.Auth;
using Retask.Application.DTOs.Responses.Auth;
using Retask.Application.Interfaces;
using Retask.Extensions;
using Retask.XCutting.HandleErrors;

namespace Retask.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting(RateLimitingExtensions.AuthPolicyName)]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public Task<OperationResult<AuthResponse>> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        return _authService.RegisterAsync(request, cancellationToken);
    }

    [HttpPost("login")]
    public Task<OperationResult<AuthResponse>> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        return _authService.LoginAsync(request, cancellationToken);
    }

    [HttpPost("refresh")]
    public Task<OperationResult<AuthResponse>> Refresh([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        return _authService.RefreshAsync(request, cancellationToken);
    }

    [HttpPost("logout")]
    public Task<OperationResult> Logout([FromBody] LogoutRequest request, CancellationToken cancellationToken)
    {
        return _authService.LogoutAsync(request, cancellationToken);
    }

    [Authorize]
    [HttpGet("me")]
    public Task<OperationResult<UserProfileDto>> Me(CancellationToken cancellationToken)
    {
        return _authService.GetCurrentUserAsync(cancellationToken);
    }

    [Authorize]
    [HttpPut("password")]
    public Task<OperationResult> ChangePassword([FromBody] ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        return _authService.ChangePasswordAsync(request, cancellationToken);
    }
}
