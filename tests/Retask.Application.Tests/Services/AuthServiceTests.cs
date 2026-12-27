using Retask.Application.DTOs.Requests.Auth;
using Retask.Application.DTOs.Responses.Auth;
using Retask.Application.Interfaces;
using Retask.Application.Services;
using Retask.Application.Tests.Fakes;
using Retask.Domain.Entities;
using Retask.XCutting.HandleErrors;

namespace Retask.Application.Tests.Services;

public class AuthServiceTests
{
    private const string ValidSecret = "Password123";
    private const string WrongSecret = "WrongPassword";
    private const string NewValidSecret = "NewSecret123";

    private static readonly DateTime RefreshExpiry = new(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private readonly FakeUserRepository _users = new();
    private readonly FakeRefreshTokenRepository _refreshTokens = new();
    private readonly FakeTokenService _tokenService = new();
    private readonly FakePasswordHasher _passwordHasher = new();
    private readonly FakeCurrentUserService _currentUser = new() { UserId = 1 };
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _sut = new AuthService(_users, _refreshTokens, _tokenService, _passwordHasher, _currentUser);
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailAlreadyExists_ReturnsConflict()
    {
        _users.Seed(new User { Email = "demo@example.com", Username = "demo", PasswordHash = "hash" });

        var result = await _sut.RegisterAsync(new RegisterRequest
        {
            Username = "other",
            Email = "demo@example.com",
            Password = ValidSecret
        });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.EmailAlreadyExists);
        _users.Users.Should().ContainSingle();
        _tokenService.GeneratedFor.Should().BeEmpty();
        _refreshTokens.Tokens.Should().BeEmpty();
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailIsNew_CreatesUserWithHashedPasswordAndIssuesTokens()
    {
        var result = await _sut.RegisterAsync(new RegisterRequest
        {
            Username = "nuria",
            Email = "nuria@example.com",
            Password = ValidSecret
        });

        result.IsSuccess.Should().BeTrue();
        var response = result.Value!;
        response.Username.Should().Be("nuria");
        response.Email.Should().Be("nuria@example.com");
        response.Token.Should().Be("token-for-nuria");
        response.RefreshToken.Should().Be("refresh-1");

        var created = _users.Users.Should().ContainSingle().Subject;
        created.PasswordHash.Should().NotBe(ValidSecret);
        _passwordHasher.Verify(ValidSecret, created.PasswordHash).Should().BeTrue();
        _tokenService.GeneratedFor.Should().ContainSingle().Which.Should().BeSameAs(created);

        var storedToken = _refreshTokens.Tokens.Should().ContainSingle().Subject;
        storedToken.UserId.Should().Be(created.Id);
        storedToken.TokenHash.Should().Be("hash:refresh-1");
        storedToken.ExpiresAt.Should().Be(RefreshExpiry);
        storedToken.RevokedAt.Should().BeNull();
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailAlreadyExistsInAnotherCase_ReturnsConflict()
    {
        _users.Seed(new User { Email = "demo@example.com", Username = "demo", PasswordHash = "hash" });

        var result = await _sut.RegisterAsync(new RegisterRequest
        {
            Username = "other",
            Email = "DEMO@Example.com",
            Password = ValidSecret
        });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.EmailAlreadyExists);
        _users.Users.Should().ContainSingle();
    }

    [Fact]
    public async Task RegisterAsync_NormalizesEmailBeforeSaving()
    {
        var result = await _sut.RegisterAsync(new RegisterRequest
        {
            Username = "nuria",
            Email = "  Nuria@Example.COM  ",
            Password = ValidSecret
        });

        result.IsSuccess.Should().BeTrue();
        result.Value!.Email.Should().Be("nuria@example.com");
        _users.Users.Should().ContainSingle().Which.Email.Should().Be("nuria@example.com");
    }

    [Fact]
    public async Task LoginAsync_WhenEmailDiffersInCase_LogsIn()
    {
        _users.Seed(new User
        {
            Email = "demo@example.com",
            Username = "demo",
            PasswordHash = _passwordHasher.Hash(ValidSecret)
        });

        var result = await _sut.LoginAsync(new LoginRequest
        {
            Email = "DEMO@EXAMPLE.COM",
            Password = ValidSecret
        });

        result.IsSuccess.Should().BeTrue();
        result.Value!.Email.Should().Be("demo@example.com");
    }

    [Fact]
    public async Task LoginAsync_WhenUserDoesNotExist_ReturnsInvalidCredentials()
    {
        var result = await _sut.LoginAsync(new LoginRequest
        {
            Email = "missing@example.com",
            Password = ValidSecret
        });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.InvalidCredentials);
        _tokenService.GeneratedFor.Should().BeEmpty();
        _refreshTokens.Tokens.Should().BeEmpty();
    }

    [Fact]
    public async Task LoginAsync_WhenPasswordIsWrong_ReturnsInvalidCredentials()
    {
        _users.Seed(new User
        {
            Email = "demo@example.com",
            Username = "demo",
            PasswordHash = _passwordHasher.Hash(ValidSecret)
        });

        var result = await _sut.LoginAsync(new LoginRequest
        {
            Email = "demo@example.com",
            Password = WrongSecret
        });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.InvalidCredentials);
        _refreshTokens.Tokens.Should().BeEmpty();
    }

    [Fact]
    public async Task LoginAsync_WhenCredentialsAreValid_ReturnsAuthResponseAndStoresRefreshToken()
    {
        _users.Seed(new User
        {
            Email = "demo@example.com",
            Username = "demo",
            PasswordHash = _passwordHasher.Hash(ValidSecret)
        });

        var result = await _sut.LoginAsync(new LoginRequest
        {
            Email = "demo@example.com",
            Password = ValidSecret
        });

        result.IsSuccess.Should().BeTrue();
        var response = result.Value!;
        response.Username.Should().Be("demo");
        response.Email.Should().Be("demo@example.com");
        response.Token.Should().Be("token-for-demo");
        response.RefreshToken.Should().Be("refresh-1");
        _refreshTokens.Tokens.Should().ContainSingle();
    }

    [Fact]
    public async Task RefreshAsync_WhenTokenDoesNotExist_ReturnsInvalidRefreshToken()
    {
        var result = await _sut.RefreshAsync(new RefreshTokenRequest { RefreshToken = "unknown" });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.InvalidRefreshToken);
        _refreshTokens.Tokens.Should().BeEmpty();
    }

    [Fact]
    public async Task RefreshAsync_WhenTokenIsRevoked_ReturnsInvalidRefreshToken()
    {
        _users.Seed(new User { Id = 1, Username = "demo", Email = "demo@example.com" });
        _refreshTokens.Seed(new RefreshToken
        {
            UserId = 1,
            TokenHash = "hash:refresh-old",
            ExpiresAt = DateTime.UtcNow.AddDays(10),
            RevokedAt = DateTime.UtcNow.AddMinutes(-1)
        });

        var result = await _sut.RefreshAsync(new RefreshTokenRequest { RefreshToken = "refresh-old" });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.InvalidRefreshToken);
        _refreshTokens.UpdatedTokens.Should().BeEmpty();
    }

    [Fact]
    public async Task RefreshAsync_WhenTokenIsExpired_ReturnsInvalidRefreshToken()
    {
        _users.Seed(new User { Id = 1, Username = "demo", Email = "demo@example.com" });
        _refreshTokens.Seed(new RefreshToken
        {
            UserId = 1,
            TokenHash = "hash:refresh-old",
            ExpiresAt = DateTime.UtcNow.AddMinutes(-1)
        });

        var result = await _sut.RefreshAsync(new RefreshTokenRequest { RefreshToken = "refresh-old" });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.InvalidRefreshToken);
        _refreshTokens.UpdatedTokens.Should().BeEmpty();
    }

    [Fact]
    public async Task RefreshAsync_WhenUserDoesNotExist_ReturnsInvalidRefreshToken()
    {
        _refreshTokens.Seed(new RefreshToken
        {
            UserId = 99,
            TokenHash = "hash:refresh-old",
            ExpiresAt = DateTime.UtcNow.AddDays(10)
        });

        var result = await _sut.RefreshAsync(new RefreshTokenRequest { RefreshToken = "refresh-old" });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.InvalidRefreshToken);
    }

    [Fact]
    public async Task RefreshAsync_WhenTokenIsValid_RevokesOldTokenAndIssuesNewPair()
    {
        var user = new User { Id = 1, Username = "demo", Email = "demo@example.com" };
        _users.Seed(user);
        var oldToken = new RefreshToken
        {
            UserId = 1,
            TokenHash = "hash:refresh-old",
            ExpiresAt = DateTime.UtcNow.AddDays(10)
        };
        _refreshTokens.Seed(oldToken);

        var result = await _sut.RefreshAsync(new RefreshTokenRequest { RefreshToken = "refresh-old" });

        result.IsSuccess.Should().BeTrue();
        result.Value!.Token.Should().Be("token-for-demo");
        result.Value.RefreshToken.Should().Be("refresh-1");
        oldToken.RevokedAt.Should().NotBeNull();
        _refreshTokens.UpdatedTokens.Should().ContainSingle().Which.Should().BeSameAs(oldToken);
        _refreshTokens.Tokens.Should().HaveCount(2);
        _refreshTokens.Tokens.Should().Contain(t => t.TokenHash == "hash:refresh-1" && t.RevokedAt == null);
    }

    [Fact]
    public async Task LogoutAsync_WhenTokenExists_RevokesItAndReturnsSuccess()
    {
        var storedToken = new RefreshToken
        {
            UserId = 1,
            TokenHash = "hash:refresh-old",
            ExpiresAt = DateTime.UtcNow.AddDays(10)
        };
        _refreshTokens.Seed(storedToken);

        var result = await _sut.LogoutAsync(new LogoutRequest { RefreshToken = "refresh-old" });

        result.IsSuccess.Should().BeTrue();
        storedToken.RevokedAt.Should().NotBeNull();
        _refreshTokens.UpdatedTokens.Should().ContainSingle().Which.Should().BeSameAs(storedToken);
    }

    [Fact]
    public async Task LogoutAsync_WhenTokenDoesNotExist_ReturnsSuccessWithoutUpdating()
    {
        var result = await _sut.LogoutAsync(new LogoutRequest { RefreshToken = "unknown" });

        result.IsSuccess.Should().BeTrue();
        _refreshTokens.UpdatedTokens.Should().BeEmpty();
    }

    [Fact]
    public async Task LogoutAsync_WhenTokenIsAlreadyRevoked_ReturnsSuccessWithoutUpdating()
    {
        var revokedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var storedToken = new RefreshToken
        {
            UserId = 1,
            TokenHash = "hash:refresh-old",
            ExpiresAt = DateTime.UtcNow.AddDays(10),
            RevokedAt = revokedAt
        };
        _refreshTokens.Seed(storedToken);

        var result = await _sut.LogoutAsync(new LogoutRequest { RefreshToken = "refresh-old" });

        result.IsSuccess.Should().BeTrue();
        storedToken.RevokedAt.Should().Be(revokedAt);
        _refreshTokens.UpdatedTokens.Should().BeEmpty();
    }

    [Fact]
    public async Task ChangePasswordAsync_WhenUserIsNotAuthenticated_ReturnsUnauthenticated()
    {
        _currentUser.UserId = null;

        var result = await _sut.ChangePasswordAsync(new ChangePasswordRequest
        {
            CurrentPassword = ValidSecret,
            NewPassword = NewValidSecret
        });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Unauthenticated);
        _users.UpdatedUsers.Should().BeEmpty();
    }

    [Fact]
    public async Task ChangePasswordAsync_WhenUserDoesNotExist_ReturnsUnauthenticated()
    {
        var result = await _sut.ChangePasswordAsync(new ChangePasswordRequest
        {
            CurrentPassword = ValidSecret,
            NewPassword = NewValidSecret
        });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Unauthenticated);
        _users.UpdatedUsers.Should().BeEmpty();
    }

    [Fact]
    public async Task ChangePasswordAsync_WhenCurrentPasswordIsWrong_ReturnsInvalidCurrentPassword()
    {
        _users.Seed(new User
        {
            Id = 1,
            Username = "demo",
            Email = "demo@example.com",
            PasswordHash = _passwordHasher.Hash(ValidSecret)
        });
        _refreshTokens.Seed(new RefreshToken
        {
            UserId = 1,
            TokenHash = "hash:refresh-old",
            ExpiresAt = DateTime.UtcNow.AddDays(10)
        });

        var result = await _sut.ChangePasswordAsync(new ChangePasswordRequest
        {
            CurrentPassword = WrongSecret,
            NewPassword = NewValidSecret
        });

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.InvalidCurrentPassword);
        _users.UpdatedUsers.Should().BeEmpty();
        _refreshTokens.Tokens.Should().ContainSingle().Which.RevokedAt.Should().BeNull();
    }

    [Fact]
    public async Task ChangePasswordAsync_WhenValid_UpdatesHashAndRevokesOnlyUsersActiveTokens()
    {
        var revokedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var user = new User
        {
            Id = 1,
            Username = "demo",
            Email = "demo@example.com",
            PasswordHash = _passwordHasher.Hash(ValidSecret)
        };
        _users.Seed(user);
        var activeToken = new RefreshToken
        {
            UserId = 1,
            TokenHash = "hash:active",
            ExpiresAt = DateTime.UtcNow.AddDays(10)
        };
        var alreadyRevokedToken = new RefreshToken
        {
            UserId = 1,
            TokenHash = "hash:revoked",
            ExpiresAt = DateTime.UtcNow.AddDays(10),
            RevokedAt = revokedAt
        };
        var otherUserToken = new RefreshToken
        {
            UserId = 2,
            TokenHash = "hash:other",
            ExpiresAt = DateTime.UtcNow.AddDays(10)
        };
        _refreshTokens.Seed(activeToken, alreadyRevokedToken, otherUserToken);

        var result = await _sut.ChangePasswordAsync(new ChangePasswordRequest
        {
            CurrentPassword = ValidSecret,
            NewPassword = NewValidSecret
        });

        result.IsSuccess.Should().BeTrue();
        _passwordHasher.Verify(NewValidSecret, user.PasswordHash).Should().BeTrue();
        _passwordHasher.Verify(ValidSecret, user.PasswordHash).Should().BeFalse();
        _users.UpdatedUsers.Should().ContainSingle().Which.Should().BeSameAs(user);
        activeToken.RevokedAt.Should().NotBeNull();
        alreadyRevokedToken.RevokedAt.Should().Be(revokedAt);
        otherUserToken.RevokedAt.Should().BeNull();
    }

    [Fact]
    public async Task GetCurrentUserAsync_WhenUserIsNotAuthenticated_ReturnsUnauthenticated()
    {
        _currentUser.UserId = null;

        var result = await _sut.GetCurrentUserAsync();

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Unauthenticated);
    }

    [Fact]
    public async Task GetCurrentUserAsync_WhenUserDoesNotExist_ReturnsUnauthenticated()
    {
        var result = await _sut.GetCurrentUserAsync();

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Unauthenticated);
    }

    [Fact]
    public async Task GetCurrentUserAsync_WhenAuthenticated_ReturnsProfile()
    {
        var createdAt = new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        _users.Seed(new User
        {
            Id = 1,
            Username = "demo",
            Email = "demo@example.com",
            IsAdmin = true,
            CreatedAt = createdAt
        });

        var result = await _sut.GetCurrentUserAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(new UserProfileDto(1, "demo", "demo@example.com", true, createdAt));
    }

    private sealed class FakeTokenService : ITokenService
    {
        private int _refreshCounter;

        public List<User> GeneratedFor { get; } = [];

        public string GenerateAccessToken(User user)
        {
            GeneratedFor.Add(user);
            return $"token-for-{user.Username}";
        }

        public GeneratedRefreshToken GenerateRefreshToken()
        {
            return new GeneratedRefreshToken($"refresh-{++_refreshCounter}", RefreshExpiry);
        }

        public string HashRefreshToken(string refreshToken)
        {
            return $"hash:{refreshToken}";
        }
    }

    private sealed class FakePasswordHasher : IPasswordHasher
    {
        public string Hash(string password)
        {
            return $"hashed:{password}";
        }

        public bool Verify(string password, string hash)
        {
            return hash == $"hashed:{password}";
        }
    }
}
