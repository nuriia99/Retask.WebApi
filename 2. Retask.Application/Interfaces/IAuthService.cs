using Retask.Application.DTOs.Requests.Auth;
using Retask.Application.DTOs.Responses.Auth;

namespace Retask.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse?> RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
}
