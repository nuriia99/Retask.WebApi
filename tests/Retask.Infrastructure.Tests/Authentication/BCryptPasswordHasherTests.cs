using Retask.Infrastructure.Authentication;

namespace Retask.Infrastructure.Tests.Authentication;

public class BCryptPasswordHasherTests
{
    private readonly BCryptPasswordHasher _sut = new();

    [Fact]
    public void Hash_ThenVerify_WithSamePassword_ReturnsTrue()
    {
        var hash = _sut.Hash("Password123");

        hash.Should().NotBe("Password123");
        _sut.Verify("Password123", hash).Should().BeTrue();
    }

    [Fact]
    public void Verify_WithWrongPassword_ReturnsFalse()
    {
        var hash = _sut.Hash("Password123");

        _sut.Verify("WrongPassword", hash).Should().BeFalse();
    }

    [Fact]
    public void Hash_SamePasswordTwice_ProducesDifferentSalts()
    {
        _sut.Hash("Password123").Should().NotBe(_sut.Hash("Password123"));
    }
}
