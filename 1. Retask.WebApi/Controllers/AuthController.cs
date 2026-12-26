using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Retask.Application.DTOs.Requests.Auth;
using Retask.Application.DTOs.Responses.Auth;
using Retask.Application.Interfaces;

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
    public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
    {
        var result = await _authService.RegisterAsync(request);
        return result is null ? BadRequest("Email already exists") : Ok(result);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var result = await _authService.LoginAsync(request);
        return result is null ? Unauthorized("Invalid credentials") : Ok(result);
    }
}
