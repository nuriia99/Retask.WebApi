using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Retask.Application.DTOs.Requests.Task;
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
    public Task<OperationResult<List<TaskDto>>> GetAll()
    {
        return _taskService.GetAllAsync();
    }

    [HttpGet("{id}")]
    public Task<OperationResult<TaskDto>> GetById(int id)
    {
        return _taskService.GetByIdAsync(id);
    }

    [HttpGet("project/{projectId}")]
    public Task<OperationResult<List<TaskDto>>> GetByProjectId(int projectId)
    {
        return _taskService.GetByProjectIdAsync(projectId);
    }

    [HttpPost]
    public Task<OperationResult<TaskDto>> Create([FromBody] CreateTaskRequest request)
    {
        return _taskService.CreateAsync(request);
    }

    [HttpPut("{id}")]
    public Task<OperationResult> Update(int id, [FromBody] UpdateTaskRequest request)
    {
        return _taskService.UpdateAsync(id, request);
    }

    [HttpDelete("{id}")]
    public Task<OperationResult> Delete(int id)
    {
        return _taskService.DeleteAsync(id);
    }
}
