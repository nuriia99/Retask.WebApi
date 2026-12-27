using Retask.Domain.Entities;

namespace Retask.Domain.Repositories;

public interface ITaskItemRepository
{
    Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<(List<TaskItem> Items, int TotalCount)> GetPagedByUserIdAsync(
        int userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<List<TaskItem>> GetDueTasksAsync(DateTime date, int userId, CancellationToken cancellationToken = default);

    Task<List<TaskItem>> GetByProjectIdAsync(int projectId, CancellationToken cancellationToken = default);

    Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken = default);

    Task UpdateAsync(TaskItem task, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
