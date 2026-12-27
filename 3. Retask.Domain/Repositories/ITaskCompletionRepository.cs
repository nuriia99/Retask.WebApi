using Retask.Domain.Entities;

namespace Retask.Domain.Repositories;

public interface ITaskCompletionRepository
{
    Task<TaskCompletion> AddAsync(TaskCompletion completion, CancellationToken cancellationToken = default);
}
