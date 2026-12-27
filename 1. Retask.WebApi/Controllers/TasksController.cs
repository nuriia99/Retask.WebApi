using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Retask.Application.DTOs.Requests.Common;
using Retask.Application.DTOs.Requests.Task;
using Retask.Application.DTOs.Responses.Common;
using Retask.Application.DTOs.Responses.Task;
using Retask.Application.Interfaces;
using Retask.XCutting.HandleErrors;

namespace Retask.WebApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public Task<OperationResult<PagedResult<TaskDto>>> GetAll([FromQuery] PaginationQuery query, CancellationToken cancellationToken)
    {
        return _taskService.GetAllAsync(query, cancellationToken);
    }

    [HttpGet("{id}")]
    public Task<OperationResult<TaskDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return _taskService.GetByIdAsync(id, cancellationToken);
    }

    [HttpGet("project/{projectId}")]
    public Task<OperationResult<List<TaskDto>>> GetByProjectId(int projectId, CancellationToken cancellationToken)
    {
        return _taskService.GetByProjectIdAsync(projectId, cancellationToken);
    }

    [HttpGet("{id}/completions")]
    public Task<OperationResult<List<TaskCompletionDto>>> GetCompletions(int id, CancellationToken cancellationToken)
    {
        return _taskService.GetCompletionsAsync(id, cancellationToken);
    }

    [HttpPost]
    public Task<OperationResult<TaskDto>> Create([FromBody] CreateTaskRequest request, CancellationToken cancellationToken)
    {
        return _taskService.CreateAsync(request, cancellationToken);
    }

    [HttpPut("{id}")]
    public Task<OperationResult> Update(int id, [FromBody] UpdateTaskRequest request, CancellationToken cancellationToken)
    {
        return _taskService.UpdateAsync(id, request, cancellationToken);
    }

    [HttpDelete("{id}")]
    public Task<OperationResult> Delete(int id, CancellationToken cancellationToken)
    {
        return _taskService.DeleteAsync(id, cancellationToken);
    }
}
