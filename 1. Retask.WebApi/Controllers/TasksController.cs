using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Retask.Application.DTOs.Requests.Task;
using Retask.Application.DTOs.Responses.Task;
using Retask.Application.Interfaces;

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
    public async Task<ActionResult<List<TaskDto>>> GetAll()
    {
        return Ok(await _taskService.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskDto>> GetById(int id)
    {
        var task = await _taskService.GetByIdAsync(id);
        return task is null ? NotFound() : Ok(task);
    }

    [HttpGet("project/{projectId}")]
    public async Task<ActionResult<List<TaskDto>>> GetByProjectId(int projectId)
    {
        return Ok(await _taskService.GetByProjectIdAsync(projectId));
    }

    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create([FromBody] CreateTaskRequest request)
    {
        var task = await _taskService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskRequest request)
    {
        return await _taskService.UpdateAsync(id, request) ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        return await _taskService.DeleteAsync(id) ? NoContent() : NotFound();
    }
}
