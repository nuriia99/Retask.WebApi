using Retask.Application.DTOs.Requests.Auth;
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

    private readonly FakeUserRepository _users = new();
    private readonly FakeTokenService _tokenService = new();
    private readonly FakePasswordHasher _passwordHasher = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _sut = new AuthService(_users, _tokenService, _passwordHasher);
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
    }

    [Fact]
    public async Task RegisterAsync_WhenEmailIsNew_CreatesUserWithHashedPasswordAndReturnsToken()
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

        var created = _users.Users.Should().ContainSingle().Subject;
        created.PasswordHash.Should().NotBe(ValidSecret);
        _passwordHasher.Verify(ValidSecret, created.PasswordHash).Should().BeTrue();
        _tokenService.GeneratedFor.Should().ContainSingle().Which.Should().BeSameAs(created);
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
    }

    [Fact]
    public async Task LoginAsync_WhenCredentialsAreValid_ReturnsAuthResponseWithToken()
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
    }

    private sealed class FakeTokenService : ITokenService
    {
        public List<User> GeneratedFor { get; } = [];

        public string GenerateToken(User user)
        {
            GeneratedFor.Add(user);
            return $"token-for-{user.Username}";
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
