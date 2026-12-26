using Microsoft.EntityFrameworkCore;

using Retask.Domain.Entities;
using Retask.Domain.Repositories;
using Retask.Infrastructure.Persistence;

namespace Retask.Infrastructure.Repositories;

public class TaskItemRepository : ITaskItemRepository
{
    private readonly RetaskDbContext _context;

    public TaskItemRepository(RetaskDbContext context)
    {
        _context = context;
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _context.TaskItems
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<List<TaskItem>> GetAllByUserIdAsync(int userId)
    {
        return await _context.TaskItems
            .Include(t => t.Project)
            .Where(t => t.CreatedByUserId == userId)
            .ToListAsync();
    }

    public async Task<List<TaskItem>> GetDueTasksAsync(DateTime date, int userId)
    {
        var tasks = await _context.TaskItems
            .Include(t => t.Project)
            .Where(t => t.CreatedByUserId == userId && t.IsActive)
            .ToListAsync();

        return tasks.Where(t => t.IsDueToday(date)).ToList();
    }

    public async Task<List<TaskItem>> GetByProjectIdAsync(int projectId)
    {
        return await _context.TaskItems
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();
    }

    public async Task<TaskItem> AddAsync(TaskItem task)
    {
        _context.TaskItems.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task UpdateAsync(TaskItem task)
    {
        _context.TaskItems.Update(task);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var task = await _context.TaskItems.FindAsync(id);
        if (task is not null)
        {
            _context.TaskItems.Remove(task);
            await _context.SaveChangesAsync();
        }
    }
}
