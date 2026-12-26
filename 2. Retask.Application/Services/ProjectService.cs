using Retask.Application.DTOs.Requests.Project;
using Retask.Application.DTOs.Responses.Project;
using Retask.Application.Interfaces;
using Retask.Application.Mappers;
using Retask.Domain.Entities;
using Retask.Domain.Repositories;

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

    public async Task<List<ProjectDto>> GetAllAsync()
    {
        var projects = await _projectRepository.GetAllByUserIdAsync(_currentUser.UserId!.Value);
        return projects.Select(p => p.ToDto()).ToList();
    }

    public async Task<ProjectDto?> GetByIdAsync(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project is null) return null;
        if (!IsOwnerOrAdmin(project.CreatedByUserId)) return null;
        return project.ToDto();
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectRequest request)
    {
        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            CreatedByUserId = _currentUser.UserId!.Value
        };
        var created = await _projectRepository.AddAsync(project);
        return created.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateProjectRequest request)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project is null) return false;
        if (!IsOwnerOrAdmin(project.CreatedByUserId)) return false;

        project.Name = request.Name;
        project.Description = request.Description;
        await _projectRepository.UpdateAsync(project);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project is null) return false;
        if (!IsOwnerOrAdmin(project.CreatedByUserId)) return false;

        await _projectRepository.DeleteAsync(id);
        return true;
    }

    private bool IsOwnerOrAdmin(int createdByUserId)
    {
        return _currentUser.IsAdmin || _currentUser.UserId == createdByUserId;
    }
}
