using Retask.Domain.Entities;
using Retask.Domain.Repositories;

namespace Retask.Application.Tests.Fakes;

internal sealed class FakeTaskItemRepository : ITaskItemRepository
{
    private readonly List<TaskItem> _tasks = [];
    private int _nextId = 1;

    public IReadOnlyList<TaskItem> Tasks => _tasks;

    public List<TaskItem> UpdatedTasks { get; } = [];

    public void Seed(params TaskItem[] tasks)
    {
        foreach (var task in tasks)
        {
            if (task.Id == 0)
            {
                task.Id = _nextId++;
            }

            _tasks.Add(task);
        }
    }

    public Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_tasks.FirstOrDefault(t => t.Id == id));
    }

    public Task<List<TaskItem>> GetAllByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_tasks.Where(t => t.CreatedByUserId == userId).ToList());
    }

    public Task<List<TaskItem>> GetDueTasksAsync(DateTime date, int userId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(
            _tasks.Where(t => t.CreatedByUserId == userId && t.IsActive && t.IsDueToday(date)).ToList());
    }

    public Task<List<TaskItem>> GetByProjectIdAsync(int projectId, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_tasks.Where(t => t.ProjectId == projectId).ToList());
    }

    public Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        if (task.Id == 0)
        {
            task.Id = _nextId++;
        }

        _tasks.Add(task);
        return Task.FromResult(task);
    }

    public Task UpdateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        UpdatedTasks.Add(task);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        _tasks.RemoveAll(t => t.Id == id);
        return Task.CompletedTask;
    }
}
