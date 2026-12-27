using Microsoft.Extensions.Configuration;
using Retask.Application.DTOs.Requests.Auth;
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
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = "test-signing-key-that-is-long-enough-for-hs256",
                ["Jwt:Issuer"] = "Retask.Tests",
                ["Jwt:Audience"] = "Retask.Tests"
            })
            .Build();

        _sut = new AuthService(_users, configuration);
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
        response.Token.Should().NotBeNullOrWhiteSpace();

        var created = _users.Users.Should().ContainSingle().Subject;
        created.PasswordHash.Should().NotBe(ValidSecret);
        BCrypt.Net.BCrypt.Verify(ValidSecret, created.PasswordHash).Should().BeTrue();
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
    }

    [Fact]
    public async Task LoginAsync_WhenPasswordIsWrong_ReturnsInvalidCredentials()
    {
        _users.Seed(new User
        {
            Email = "demo@example.com",
            Username = "demo",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(ValidSecret)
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
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(ValidSecret)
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
        response.Token.Split('.').Should().HaveCount(3);
    }
}
