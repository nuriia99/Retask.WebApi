using Retask.Application.DTOs.Requests.Task;
using Retask.Application.DTOs.Responses.Task;
using Retask.XCutting.HandleErrors;

namespace Retask.Application.Interfaces;

public interface ITaskService
{
    Task<OperationResult<List<TaskDto>>> GetAllAsync();

    Task<OperationResult<TaskDto>> GetByIdAsync(int id);

    Task<OperationResult<List<TaskDto>>> GetByProjectIdAsync(int projectId);

    Task<OperationResult<TaskDto>> CreateAsync(CreateTaskRequest request);

    Task<OperationResult> UpdateAsync(int id, UpdateTaskRequest request);

    Task<OperationResult> DeleteAsync(int id);
}
