using Retask.Application.DTOs.Requests.Common;
using Retask.Application.DTOs.Requests.Task;
using Retask.Application.DTOs.Responses.Common;
using Retask.Application.DTOs.Responses.Task;
using Retask.XCutting.HandleErrors;

namespace Retask.Application.Interfaces;

public interface ITaskService
{
    Task<OperationResult<PagedResult<TaskDto>>> GetAllAsync(PaginationQuery query, CancellationToken cancellationToken = default);

    Task<OperationResult<TaskDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<OperationResult<List<TaskDto>>> GetByProjectIdAsync(int projectId, CancellationToken cancellationToken = default);

    Task<OperationResult<List<TaskCompletionDto>>> GetCompletionsAsync(int taskId, CancellationToken cancellationToken = default);

    Task<OperationResult<TaskDto>> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken = default);

    Task<OperationResult> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default);

    Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
