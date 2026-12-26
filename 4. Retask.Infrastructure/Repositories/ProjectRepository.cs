using Microsoft.EntityFrameworkCore;

using Retask.Domain.Entities;
using Retask.Domain.Repositories;
using Retask.Infrastructure.Persistence;

namespace Retask.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly RetaskDbContext _context;

    public ProjectRepository(RetaskDbContext context)
    {
        _context = context;
    }

    public async Task<Project?> GetByIdAsync(int id)
    {
        return await _context.Projects.FindAsync(id);
    }

    public async Task<List<Project>> GetAllByUserIdAsync(int userId)
    {
        return await _context.Projects
            .Where(p => p.CreatedByUserId == userId)
            .ToListAsync();
    }

    public async Task<Project> AddAsync(Project project)
    {
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async Task UpdateAsync(Project project)
    {
        _context.Projects.Update(project);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var project = await _context.Projects.FindAsync(id);
        if (project is not null)
        {
            _context.Projects.Remove(project);
            await _context.SaveChangesAsync();
        }
    }
}
