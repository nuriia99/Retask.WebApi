using Retask.Domain.Entities;
using Retask.Domain.Repositories;

namespace Retask.Application.Tests.Fakes;

internal sealed class FakeRefreshTokenRepository : IRefreshTokenRepository
{
    private readonly List<RefreshToken> _tokens = [];
    private int _nextId = 1;

    public IReadOnlyList<RefreshToken> Tokens => _tokens;

    public List<RefreshToken> UpdatedTokens { get; } = [];

    public void Seed(params RefreshToken[] tokens)
    {
        foreach (var token in tokens)
        {
            if (token.Id == 0)
            {
                token.Id = _nextId++;
            }

            _tokens.Add(token);
        }
    }

    public Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_tokens.FirstOrDefault(t => t.TokenHash == tokenHash));
    }

    public Task<RefreshToken> AddAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        if (refreshToken.Id == 0)
        {
            refreshToken.Id = _nextId++;
        }

        _tokens.Add(refreshToken);
        return Task.FromResult(refreshToken);
    }

    public Task UpdateAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        UpdatedTokens.Add(refreshToken);
        return Task.CompletedTask;
    }

    public Task RevokeAllForUserAsync(int userId, DateTime revokedAt, CancellationToken cancellationToken = default)
    {
        foreach (var token in _tokens.Where(t => t.UserId == userId && t.RevokedAt is null))
        {
            token.RevokedAt = revokedAt;
        }

        return Task.CompletedTask;
    }
}
