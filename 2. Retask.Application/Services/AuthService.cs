using Retask.Application.DTOs.Requests.Auth;
using Retask.Application.DTOs.Responses.Auth;
using Retask.Application.Interfaces;
using Retask.Domain.Entities;
using Retask.Domain.Repositories;
using Retask.XCutting.HandleErrors;

namespace Retask.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;

    public AuthService(IUserRepository userRepository, ITokenService tokenService)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
    }

    public async Task<OperationResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (existing is not null)
        {
            return OperationResult<AuthResponse>.Failure(Errors.EmailAlreadyExists);
        }

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = HashPassword(request.Password)
        };

        var created = await _userRepository.AddAsync(user, cancellationToken);

        return OperationResult<AuthResponse>.Success(
            new AuthResponse(created.Id, created.Username, created.Email, _tokenService.GenerateToken(created)));
    }

    public async Task<OperationResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
        if (user is null || !VerifyPassword(request.Password, user.PasswordHash))
        {
            return OperationResult<AuthResponse>.Failure(Errors.InvalidCredentials);
        }

        return OperationResult<AuthResponse>.Success(
            new AuthResponse(user.Id, user.Username, user.Email, _tokenService.GenerateToken(user)));
    }

    private static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    private static bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
