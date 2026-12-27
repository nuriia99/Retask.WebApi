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

    public async Task<TaskItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.TaskItems
            .AsNoTracking()
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<(List<TaskItem> Items, int TotalCount)> GetPagedByUserIdAsync(
        int userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.TaskItems
            .AsNoTracking()
            .Where(t => t.CreatedByUserId == userId);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Include(t => t.Project)
            .OrderBy(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<List<TaskItem>> GetDueTasksAsync(DateTime date, int userId, CancellationToken cancellationToken = default)
    {
        return await ApplyDueFilter(_context.TaskItems, date, userId).ToListAsync(cancellationToken);
    }

    internal static IQueryable<TaskItem> ApplyDueFilter(IQueryable<TaskItem> query, DateTime date, int userId)
    {
        return query
            .AsNoTracking()
            .Include(t => t.Project)
            .Where(t => t.CreatedByUserId == userId
                && t.IsActive
                && (t.LastCompletedDate == null || t.LastCompletedDate.Value.AddDays(t.RecurrenceDays) <= date));
    }

    public async Task<List<TaskItem>> GetByProjectIdAsync(int projectId, CancellationToken cancellationToken = default)
    {
        return await _context.TaskItems
            .AsNoTracking()
            .Include(t => t.Project)
            .Where(t => t.ProjectId == projectId)
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskItem> AddAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        _context.TaskItems.Add(task);
        await _context.SaveChangesAsync(cancellationToken);
        return task;
    }

    public async Task UpdateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        _context.TaskItems.Update(task);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var task = await _context.TaskItems.FindAsync([id], cancellationToken);
        if (task is not null)
        {
            _context.TaskItems.Remove(task);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
