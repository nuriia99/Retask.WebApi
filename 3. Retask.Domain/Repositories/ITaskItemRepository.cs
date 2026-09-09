using Retask.Domain.Entities;

namespace Retask.Domain.Repositories;

public interface ITaskItemRepository
{
    Task<TaskItem?> GetByIdAsync(int id);
    Task<List<TaskItem>> GetAllAsync();
    Task<List<TaskItem>> GetDueTasksAsync(DateTime date);
    Task<List<TaskItem>> GetByProjectIdAsync(int projectId);
    Task<TaskItem> AddAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(int id);
}
