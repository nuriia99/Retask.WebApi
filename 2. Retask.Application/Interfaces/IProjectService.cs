using Retask.Application.DTOs.Requests.Project;
using Retask.Application.DTOs.Responses.Project;
using Retask.XCutting.HandleErrors;

namespace Retask.Application.Interfaces;

public interface IProjectService
{
    Task<OperationResult<List<ProjectDto>>> GetAllAsync();

    Task<OperationResult<ProjectDto>> GetByIdAsync(int id);

    Task<OperationResult<ProjectDto>> CreateAsync(CreateProjectRequest request);

    Task<OperationResult> UpdateAsync(int id, UpdateProjectRequest request);

    Task<OperationResult> DeleteAsync(int id);
}
