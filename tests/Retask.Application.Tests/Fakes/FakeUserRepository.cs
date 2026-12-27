using Retask.Domain.Entities;
using Retask.Domain.Repositories;

namespace Retask.Application.Tests.Fakes;

internal sealed class FakeUserRepository : IUserRepository
{
    private readonly List<User> _users = [];
    private int _nextId = 1;

    public IReadOnlyList<User> Users => _users;

    public List<User> UpdatedUsers { get; } = [];

    public void Seed(params User[] users)
    {
        foreach (var user in users)
        {
            if (user.Id == 0)
            {
                user.Id = _nextId++;
            }

            _users.Add(user);
        }
    }

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_users.FirstOrDefault(u => u.Email.ToLower() == email));
    }

    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_users.FirstOrDefault(u => u.Id == id));
    }

    public Task<User> AddAsync(User user, CancellationToken cancellationToken = default)
    {
        if (user.Id == 0)
        {
            user.Id = _nextId++;
        }

        _users.Add(user);
        return Task.FromResult(user);
    }

    public Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        UpdatedUsers.Add(user);
        return Task.CompletedTask;
    }
}
