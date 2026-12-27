using Retask.Domain.Entities;
using Retask.Domain.Repositories;

namespace Retask.Application.Tests.Fakes;

internal sealed class FakeTaskCompletionRepository : ITaskCompletionRepository
{
    private readonly List<TaskCompletion> _completions = [];
    private int _nextId = 1;

    public IReadOnlyList<TaskCompletion> Completions => _completions;

    public DateTime? LastRequestedDate { get; private set; }

    public Task<TaskCompletion> AddAsync(TaskCompletion completion, CancellationToken cancellationToken = default)
    {
        if (completion.Id == 0)
        {
            completion.Id = _nextId++;
        }

        _completions.Add(completion);
        return Task.FromResult(completion);
    }

    public Task<List<TaskCompletion>> GetByTaskItemIdAsync(int taskItemId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_completions
            .Where(c => c.TaskItemId == taskItemId)
            .OrderByDescending(c => c.CompletedAt)
            .ThenByDescending(c => c.Id)
            .ToList());
    }

    public Task<List<TaskCompletion>> GetByDateAsync(DateTime date, int userId, CancellationToken cancellationToken = default)
    {
        LastRequestedDate = date;

        return Task.FromResult(_completions
            .Where(c => c.TaskItem?.CreatedByUserId == userId && c.CompletedAt.Date == date.Date)
            .OrderByDescending(c => c.CompletedAt)
            .ThenByDescending(c => c.Id)
            .ToList());
    }
}
