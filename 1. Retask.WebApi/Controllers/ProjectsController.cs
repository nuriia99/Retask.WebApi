using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Retask.Application.DTOs.Requests.Common;
using Retask.Application.DTOs.Requests.Project;
using Retask.Application.DTOs.Responses.Common;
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
    public Task<OperationResult<PagedResult<ProjectDto>>> GetAll([FromQuery] PaginationQuery query, CancellationToken cancellationToken)
    {
        return _projectService.GetAllAsync(query, cancellationToken);
    }

    [HttpGet("{id}")]
    public Task<OperationResult<ProjectDto>> GetById(int id, CancellationToken cancellationToken)
    {
        return _projectService.GetByIdAsync(id, cancellationToken);
    }

    [HttpPost]
    public Task<OperationResult<ProjectDto>> Create([FromBody] CreateProjectRequest request, CancellationToken cancellationToken)
    {
        return _projectService.CreateAsync(request, cancellationToken);
    }

    [HttpPut("{id}")]
    public Task<OperationResult> Update(int id, [FromBody] UpdateProjectRequest request, CancellationToken cancellationToken)
    {
        return _projectService.UpdateAsync(id, request, cancellationToken);
    }

    [HttpDelete("{id}")]
    public Task<OperationResult> Delete(int id, CancellationToken cancellationToken)
    {
        return _projectService.DeleteAsync(id, cancellationToken);
    }
}
