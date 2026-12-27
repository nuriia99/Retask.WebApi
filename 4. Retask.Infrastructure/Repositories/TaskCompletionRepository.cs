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
}
