using Retask.Domain.Entities;
using Retask.Domain.Repositories;

namespace Retask.Application.Tests.Fakes;

internal sealed class FakeProjectRepository : IProjectRepository
{
    private readonly List<Project> _projects = [];
    private int _nextId = 1;

    public IReadOnlyList<Project> Projects => _projects;

    public List<Project> UpdatedProjects { get; } = [];

    public void Seed(params Project[] projects)
    {
        foreach (var project in projects)
        {
            if (project.Id == 0)
            {
                project.Id = _nextId++;
            }

            _projects.Add(project);
        }
    }

    public Task<Project?> GetByIdAsync(int id)
    {
        return Task.FromResult(_projects.FirstOrDefault(p => p.Id == id));
    }

    public Task<List<Project>> GetAllByUserIdAsync(int userId)
    {
        return Task.FromResult(_projects.Where(p => p.CreatedByUserId == userId).ToList());
    }

    public Task<Project> AddAsync(Project project)
    {
        if (project.Id == 0)
        {
            project.Id = _nextId++;
        }

        _projects.Add(project);
        return Task.FromResult(project);
    }

    public Task UpdateAsync(Project project)
    {
        UpdatedProjects.Add(project);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id)
    {
        _projects.RemoveAll(p => p.Id == id);
        return Task.CompletedTask;
    }
}
