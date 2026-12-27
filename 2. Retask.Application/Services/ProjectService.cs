using Retask.Application.DTOs.Requests.Common;
using Retask.Application.DTOs.Requests.Project;
using Retask.Application.DTOs.Responses.Common;
using Retask.Application.DTOs.Responses.Project;
using Retask.Application.Interfaces;
using Retask.Application.Mappers;
using Retask.Domain.Entities;
using Retask.Domain.Repositories;
using Retask.XCutting.HandleErrors;

namespace Retask.Application.Services;

public class ProjectService : IProjectService
{
    private readonly IProjectRepository _projectRepository;
    private readonly ICurrentUserService _currentUser;

    public ProjectService(IProjectRepository projectRepository, ICurrentUserService currentUser)
    {
        _projectRepository = projectRepository;
        _currentUser = currentUser;
    }

    public async Task<OperationResult<PagedResult<ProjectDto>>> GetAllAsync(PaginationQuery query, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return OperationResult<PagedResult<ProjectDto>>.Failure(Errors.Unauthenticated);
        }

        var (projects, totalCount) = await _projectRepository.GetPagedByUserIdAsync(
            userId.Value,
            query.Page,
            query.PageSize,
            cancellationToken);

        return OperationResult<PagedResult<ProjectDto>>.Success(new PagedResult<ProjectDto>(
            projects.Select(p => p.ToDto()).ToList(),
            query.Page,
            query.PageSize,
            totalCount));
    }

    public async Task<OperationResult<ProjectDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return OperationResult<ProjectDto>.Failure(Errors.Unauthenticated);
        }

        var project = await _projectRepository.GetByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return OperationResult<ProjectDto>.Failure(Errors.ProjectNotFound);
        }

        if (!_currentUser.CanAccess(project.CreatedByUserId))
        {
            return OperationResult<ProjectDto>.Failure(Errors.Forbidden);
        }

        return OperationResult<ProjectDto>.Success(project.ToDto());
    }

    public async Task<OperationResult<ProjectDto>> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return OperationResult<ProjectDto>.Failure(Errors.Unauthenticated);
        }

        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            CreatedByUserId = userId.Value
        };
        var created = await _projectRepository.AddAsync(project, cancellationToken);
        return OperationResult<ProjectDto>.Success(created.ToDto());
    }

    public async Task<OperationResult> UpdateAsync(int id, UpdateProjectRequest request, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return OperationResult.Failure(Errors.Unauthenticated);
        }

        var project = await _projectRepository.GetByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return OperationResult.Failure(Errors.ProjectNotFound);
        }

        if (!_currentUser.CanAccess(project.CreatedByUserId))
        {
            return OperationResult.Failure(Errors.Forbidden);
        }

        project.Name = request.Name;
        project.Description = request.Description;
        await _projectRepository.UpdateAsync(project, cancellationToken);
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return OperationResult.Failure(Errors.Unauthenticated);
        }

        var project = await _projectRepository.GetByIdAsync(id, cancellationToken);
        if (project is null)
        {
            return OperationResult.Failure(Errors.ProjectNotFound);
        }

        if (!_currentUser.CanAccess(project.CreatedByUserId))
        {
            return OperationResult.Failure(Errors.Forbidden);
        }

        await _projectRepository.DeleteAsync(id, cancellationToken);
        return OperationResult.Success();
    }
}
