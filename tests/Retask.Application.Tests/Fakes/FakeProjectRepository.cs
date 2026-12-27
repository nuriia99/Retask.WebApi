using Retask.Domain.Entities;
using Retask.Domain.Repositories;

namespace Retask.Application.Tests.Fakes;

internal sealed class FakeProjectRepository : IProjectRepository
{
    private readonly List<Project> _projects = [];
    private int _nextId = 1;

    public IReadOnlyList<Project> Projects => _projects;

    public List<Project> UpdatedProjects { get; } = [];

    public CancellationToken LastGetByIdToken { get; private set; }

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

    public Task<Project?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        LastGetByIdToken = cancellationToken;
        return Task.FromResult(_projects.FirstOrDefault(p => p.Id == id));
    }

    public Task<(List<Project> Items, int TotalCount)> GetPagedByUserIdAsync(
        int userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _projects
            .Where(p => p.CreatedByUserId == userId)
            .OrderBy(p => p.Id)
            .ToList();
        var items = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Task.FromResult((items, query.Count));
    }

    public Task<Project> AddAsync(Project project, CancellationToken cancellationToken = default)
    {
        if (project.Id == 0)
        {
            project.Id = _nextId++;
        }

        _projects.Add(project);
        return Task.FromResult(project);
    }

    public Task UpdateAsync(Project project, CancellationToken cancellationToken = default)
    {
        UpdatedProjects.Add(project);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        _projects.RemoveAll(p => p.Id == id);
        return Task.CompletedTask;
    }
}
