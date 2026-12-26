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

    public async Task<TaskCompletion> AddAsync(TaskCompletion completion)
    {
        _context.TaskCompletions.Add(completion);
        await _context.SaveChangesAsync();
        return completion;
    }

    public async Task<List<TaskCompletion>> GetByTaskItemIdAsync(int taskItemId)
    {
        return await _context.TaskCompletions
            .Where(c => c.TaskItemId == taskItemId)
            .OrderByDescending(c => c.CompletedAt)
            .ToListAsync();
    }

    public async Task<List<TaskCompletion>> GetByDateAsync(DateTime date)
    {
        var startOfDay = date.Date;
        var endOfDay = startOfDay.AddDays(1);

        return await _context.TaskCompletions
            .Include(c => c.TaskItem)
            .Where(c => c.CompletedAt >= startOfDay && c.CompletedAt < endOfDay)
            .ToListAsync();
    }
}
