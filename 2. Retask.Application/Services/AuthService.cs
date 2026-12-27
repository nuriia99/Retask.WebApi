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
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ICurrentUserService _currentUser;

    public AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        ITokenService tokenService,
        IPasswordHasher passwordHasher,
        ICurrentUserService currentUser)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
        _currentUser = currentUser;
    }

    public async Task<OperationResult<AuthResponse>> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var email = NormalizeEmail(request.Email);
        var existing = await _userRepository.GetByEmailAsync(email, cancellationToken);
        if (existing is not null)
        {
            return OperationResult<AuthResponse>.Failure(Errors.EmailAlreadyExists);
        }

        var user = new User
        {
            Username = request.Username,
            Email = email,
            PasswordHash = _passwordHasher.Hash(request.Password)
        };

        var created = await _userRepository.AddAsync(user, cancellationToken);
        return await IssueTokensAsync(created, cancellationToken);
    }

    public async Task<OperationResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userRepository.GetByEmailAsync(NormalizeEmail(request.Email), cancellationToken);
        if (user is null || !_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return OperationResult<AuthResponse>.Failure(Errors.InvalidCredentials);
        }

        return await IssueTokensAsync(user, cancellationToken);
    }

    public async Task<OperationResult<AuthResponse>> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
    {
        var tokenHash = _tokenService.HashRefreshToken(request.RefreshToken);
        var storedToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);
        var now = DateTime.UtcNow;

        if (storedToken is null || !storedToken.IsActive(now))
        {
            return OperationResult<AuthResponse>.Failure(Errors.InvalidRefreshToken);
        }

        var user = await _userRepository.GetByIdAsync(storedToken.UserId, cancellationToken);
        if (user is null)
        {
            return OperationResult<AuthResponse>.Failure(Errors.InvalidRefreshToken);
        }

        storedToken.RevokedAt = now;
        await _refreshTokenRepository.UpdateAsync(storedToken, cancellationToken);

        return await IssueTokensAsync(user, cancellationToken);
    }

    public async Task<OperationResult> LogoutAsync(LogoutRequest request, CancellationToken cancellationToken = default)
    {
        var tokenHash = _tokenService.HashRefreshToken(request.RefreshToken);
        var storedToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash, cancellationToken);

        if (storedToken is not null && storedToken.RevokedAt is null)
        {
            storedToken.RevokedAt = DateTime.UtcNow;
            await _refreshTokenRepository.UpdateAsync(storedToken, cancellationToken);
        }

        return OperationResult.Success();
    }

    public async Task<OperationResult> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return OperationResult.Failure(Errors.Unauthenticated);
        }

        var user = await _userRepository.GetByIdAsync(userId.Value, cancellationToken);
        if (user is null)
        {
            return OperationResult.Failure(Errors.Unauthenticated);
        }

        if (!_passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            return OperationResult.Failure(Errors.InvalidCurrentPassword);
        }

        user.PasswordHash = _passwordHasher.Hash(request.NewPassword);
        await _userRepository.UpdateAsync(user, cancellationToken);
        await _refreshTokenRepository.RevokeAllForUserAsync(userId.Value, DateTime.UtcNow, cancellationToken);

        return OperationResult.Success();
    }

    public async Task<OperationResult<UserProfileDto>> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return OperationResult<UserProfileDto>.Failure(Errors.Unauthenticated);
        }

        var user = await _userRepository.GetByIdAsync(userId.Value, cancellationToken);
        if (user is null)
        {
            return OperationResult<UserProfileDto>.Failure(Errors.Unauthenticated);
        }

        return OperationResult<UserProfileDto>.Success(
            new UserProfileDto(user.Id, user.Username, user.Email, user.IsAdmin, user.CreatedAt));
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToLowerInvariant();
    }

    private async Task<OperationResult<AuthResponse>> IssueTokensAsync(User user, CancellationToken cancellationToken)
    {
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();

        await _refreshTokenRepository.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = _tokenService.HashRefreshToken(refreshToken.Token),
            ExpiresAt = refreshToken.ExpiresAt
        }, cancellationToken);

        return OperationResult<AuthResponse>.Success(
            new AuthResponse(user.Id, user.Username, user.Email, accessToken, refreshToken.Token));
    }
}
