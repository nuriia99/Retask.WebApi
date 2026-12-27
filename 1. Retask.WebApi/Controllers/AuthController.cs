using Microsoft.AspNetCore.Mvc;
using Retask.Application.DTOs.Requests.Auth;
using Retask.Application.DTOs.Responses.Auth;
using Retask.Application.Interfaces;
using Retask.XCutting.HandleErrors;

namespace Retask.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public Task<OperationResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        return _authService.RegisterAsync(request);
    }

    [HttpPost("login")]
    public Task<OperationResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        return _authService.LoginAsync(request);
    }
}
