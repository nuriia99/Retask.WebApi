using Retask.Application.DTOs.Responses.Task;
using Retask.Application.DTOs.Requests.Task;

namespace Retask.Application.Interfaces;

public interface ITaskService
{
    Task<List<TaskDto>> GetAllAsync();
    Task<TaskDto?> GetByIdAsync(int id);
    Task<List<TaskDto>> GetByProjectIdAsync(int projectId);
    Task<TaskDto> CreateAsync(CreateTaskRequest request);
    Task<bool> UpdateAsync(int id, UpdateTaskRequest request);
    Task<bool> DeleteAsync(int id);
}
