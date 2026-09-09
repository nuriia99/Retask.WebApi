using Retask.Domain.Entities;

namespace Retask.Domain.Repositories;

public interface ITaskCompletionRepository
{
    Task<TaskCompletion> AddAsync(TaskCompletion completion);
    Task<List<TaskCompletion>> GetByTaskItemIdAsync(int taskItemId);
    Task<List<TaskCompletion>> GetByDateAsync(DateTime date);
}
