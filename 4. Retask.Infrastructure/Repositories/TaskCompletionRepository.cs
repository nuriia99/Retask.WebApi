using Microsoft.EntityFrameworkCore;
using Retask.Domain.Entities;
using Retask.Domain.Repositories;
using Retask.Infrastructure.Persistence;

namespace Retask.Infrastructure.Repositories;

public class TaskCompletionRepository : ITaskCompletionRepository
{
    private readonly RetaskDbContext _context;

    public TaskCompletionRepository(RetaskDbContext context)
    {
        _context = context;
    }

    public async Task<TaskCompletion> AddAsync(TaskCompletion completion, CancellationToken cancellationToken = default)
    {
        _context.TaskCompletions.Add(completion);
        await _context.SaveChangesAsync(cancellationToken);
        return completion;
    }

    public async Task<List<TaskCompletion>> GetByTaskItemIdAsync(int taskItemId, CancellationToken cancellationToken = default)
    {
        return await _context.TaskCompletions
            .AsNoTracking()
            .Where(c => c.TaskItemId == taskItemId)
            .OrderByDescending(c => c.CompletedAt)
            .ThenByDescending(c => c.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<TaskCompletion>> GetByDateAsync(DateTime date, int userId, CancellationToken cancellationToken = default)
    {
        var startOfDay = DateTime.SpecifyKind(date.Date, DateTimeKind.Utc);
        var endOfDay = startOfDay.AddDays(1);

        return await _context.TaskCompletions
            .AsNoTracking()
            .Include(c => c.TaskItem)
            .Where(c => c.TaskItem.CreatedByUserId == userId
                && c.CompletedAt >= startOfDay
                && c.CompletedAt < endOfDay)
            .OrderByDescending(c => c.CompletedAt)
            .ThenByDescending(c => c.Id)
            .ToListAsync(cancellationToken);
    }
}
