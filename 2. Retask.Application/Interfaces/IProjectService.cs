using Retask.Application.DTOs.Requests.Project;
using Retask.Application.DTOs.Responses.Project;
using Retask.XCutting.HandleErrors;

namespace Retask.Application.Interfaces;

public interface IProjectService
{
    Task<OperationResult<List<ProjectDto>>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<OperationResult<ProjectDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<OperationResult<ProjectDto>> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken = default);

    Task<OperationResult> UpdateAsync(int id, UpdateProjectRequest request, CancellationToken cancellationToken = default);

    Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
