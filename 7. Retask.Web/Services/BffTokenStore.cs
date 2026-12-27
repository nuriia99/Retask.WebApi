using System.Collections.Concurrent;

namespace Retask.Web.Services;

public sealed class BffTokenStore
{
    private readonly ConcurrentDictionary<string, BffTokens> _sessions = new();

    public string Create(BffTokens tokens)
    {
        var sessionId = Guid.NewGuid().ToString("N");
        _sessions[sessionId] = tokens;
        return sessionId;
    }

    public bool TryGet(string sessionId, out BffTokens tokens)
    {
        if (_sessions.TryGetValue(sessionId, out var value))
        {
            tokens = value;
            return true;
        }

        tokens = null!;
        return false;
    }

    public void Update(string sessionId, BffTokens tokens)
    {
        _sessions[sessionId] = tokens;
    }

    public void Remove(string sessionId)
    {
        _sessions.TryRemove(sessionId, out _);
    }
}
