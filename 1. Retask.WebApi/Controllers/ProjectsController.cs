using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Retask.Application.DTOs.Requests.Project;
using Retask.Application.DTOs.Responses.Project;
using Retask.Application.Interfaces;
using Retask.XCutting.HandleErrors;

namespace Retask.WebApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpGet]
    public Task<OperationResult<List<ProjectDto>>> GetAll()
    {
        return _projectService.GetAllAsync();
    }

    [HttpGet("{id}")]
    public Task<OperationResult<ProjectDto>> GetById(int id)
    {
        return _projectService.GetByIdAsync(id);
    }

    [HttpPost]
    public Task<OperationResult<ProjectDto>> Create([FromBody] CreateProjectRequest request)
    {
        return _projectService.CreateAsync(request);
    }

    [HttpPut("{id}")]
    public Task<OperationResult> Update(int id, [FromBody] UpdateProjectRequest request)
    {
        return _projectService.UpdateAsync(id, request);
    }

    [HttpDelete("{id}")]
    public Task<OperationResult> Delete(int id)
    {
        return _projectService.DeleteAsync(id);
    }
}
