using Retask.Application.DTOs.Requests.Project;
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

    public async Task<OperationResult<List<ProjectDto>>> GetAllAsync()
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return OperationResult<List<ProjectDto>>.Failure(Errors.Unauthenticated);
        }

        var projects = await _projectRepository.GetAllByUserIdAsync(userId.Value);
        return OperationResult<List<ProjectDto>>.Success(projects.Select(p => p.ToDto()).ToList());
    }

    public async Task<OperationResult<ProjectDto>> GetByIdAsync(int id)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return OperationResult<ProjectDto>.Failure(Errors.Unauthenticated);
        }

        var project = await _projectRepository.GetByIdAsync(id);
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

    public async Task<OperationResult<ProjectDto>> CreateAsync(CreateProjectRequest request)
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
        var created = await _projectRepository.AddAsync(project);
        return OperationResult<ProjectDto>.Success(created.ToDto());
    }

    public async Task<OperationResult> UpdateAsync(int id, UpdateProjectRequest request)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return OperationResult.Failure(Errors.Unauthenticated);
        }

        var project = await _projectRepository.GetByIdAsync(id);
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
        await _projectRepository.UpdateAsync(project);
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return OperationResult.Failure(Errors.Unauthenticated);
        }

        var project = await _projectRepository.GetByIdAsync(id);
        if (project is null)
        {
            return OperationResult.Failure(Errors.ProjectNotFound);
        }

        if (!_currentUser.CanAccess(project.CreatedByUserId))
        {
            return OperationResult.Failure(Errors.Forbidden);
        }

        await _projectRepository.DeleteAsync(id);
        return OperationResult.Success();
    }
}
