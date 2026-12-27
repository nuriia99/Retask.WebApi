using Retask.Domain.Entities;
using Retask.Domain.Repositories;

namespace Retask.Application.Tests.Fakes;

internal sealed class FakeTaskCompletionRepository : ITaskCompletionRepository
{
    private readonly List<TaskCompletion> _completions = [];
    private int _nextId = 1;

    public IReadOnlyList<TaskCompletion> Completions => _completions;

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
        return Task.FromResult(
            _completions
                .Where(c => c.TaskItemId == taskItemId)
                .OrderByDescending(c => c.CompletedAt)
                .ToList());
    }

    public Task<List<TaskCompletion>> GetByDateAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_completions.Where(c => c.CompletedAt.Date == date.Date).ToList());
    }
}
