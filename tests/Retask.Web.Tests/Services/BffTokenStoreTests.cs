using Retask.Web.Services;

namespace Retask.Web.Tests.Services;

public class BffTokenStoreTests
{
    private readonly BffTokenStore _sut = new();

    [Fact]
    public void Create_ReturnsUniqueSessionIdsWithTokens()
    {
        var first = _sut.Create(new BffTokens("access-1", "refresh-1"));
        var second = _sut.Create(new BffTokens("access-2", "refresh-2"));

        first.Should().NotBe(second);
        _sut.TryGet(first, out var firstTokens).Should().BeTrue();
        firstTokens.AccessToken.Should().Be("access-1");
        _sut.TryGet(second, out var secondTokens).Should().BeTrue();
        secondTokens.RefreshToken.Should().Be("refresh-2");
    }

    [Fact]
    public void Update_ReplacesTokensForSession()
    {
        var sessionId = _sut.Create(new BffTokens("access-1", "refresh-1"));

        _sut.Update(sessionId, new BffTokens("access-2", "refresh-2"));

        _sut.TryGet(sessionId, out var tokens).Should().BeTrue();
        tokens.AccessToken.Should().Be("access-2");
        tokens.RefreshToken.Should().Be("refresh-2");
    }

    [Fact]
    public void Remove_DeletesSession()
    {
        var sessionId = _sut.Create(new BffTokens("access-1", "refresh-1"));

        _sut.Remove(sessionId);

        _sut.TryGet(sessionId, out _).Should().BeFalse();
    }
}
