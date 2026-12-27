using Retask.Domain.Entities;

namespace Retask.Domain.Repositories;

public interface ITaskCompletionRepository
{
    Task<TaskCompletion> AddAsync(TaskCompletion completion, CancellationToken cancellationToken = default);

    Task<List<TaskCompletion>> GetByTaskItemIdAsync(int taskItemId, CancellationToken cancellationToken = default);

    Task<List<TaskCompletion>> GetByDateAsync(DateTime date, int userId, CancellationToken cancellationToken = default);
}
