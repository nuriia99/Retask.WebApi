using Retask.Application.DTOs.Responses.Plan;
using Retask.Application.DTOs.Responses.Task;
using Retask.Application.DTOs.Requests.Plan;
using Retask.Application.Interfaces;
using Retask.Application.Mappers;
using Retask.Domain.Entities;
using Retask.Domain.Repositories;

namespace Retask.Application.Services;

public class PlanService : IPlanService
{
    private readonly ITaskItemRepository _taskRepository;
    private readonly ITaskCompletionRepository _completionRepository;
    private readonly ICurrentUserService _currentUser;

    public PlanService(ITaskItemRepository taskRepository, ITaskCompletionRepository completionRepository, ICurrentUserService currentUser)
    {
        _taskRepository = taskRepository;
        _completionRepository = completionRepository;
        _currentUser = currentUser;
    }

    public async Task<PlanResponse> GetDailyPlanAsync(int availableMinutes)
    {
        var userId = _currentUser.UserId!.Value;
        var today = DateTime.UtcNow.Date;
        var dueTasks = await _taskRepository.GetDueTasksAsync(today, userId);

        var sorted = dueTasks
            .OrderBy(t => t.Priority)
            .ThenBy(t => t.EstimatedMinutes)
            .ToList();

        var planned = new List<PlannedTaskDto>();
        int remaining = availableMinutes;

        foreach (var task in sorted)
        {
            if (task.EstimatedMinutes <= remaining)
            {
                planned.Add(task.ToPlannedDto());
                remaining -= task.EstimatedMinutes;
            }
        }

        int totalPlanned = availableMinutes - remaining;

        return new PlanResponse(availableMinutes, totalPlanned, planned);
    }

    public async Task<bool> MarkCompletionAsync(MarkCompletionRequest request)
    {
        var userId = _currentUser.UserId!.Value;
        var task = await _taskRepository.GetByIdAsync(request.TaskItemId);
        if (task is null) return false;
        if (!IsOwnerOrAdmin(task.CreatedByUserId)) return false;

        var completion = new TaskCompletion
        {
            TaskItemId = request.TaskItemId,
            WasCompleted = request.WasCompleted,
            Notes = request.Notes,
            CompletedAt = DateTime.UtcNow
        };

        await _completionRepository.AddAsync(completion);

        if (request.WasCompleted)
        {
            task.LastCompletedDate = DateTime.UtcNow;
            await _taskRepository.UpdateAsync(task);
        }

        return true;
    }

    private bool IsOwnerOrAdmin(int createdByUserId)
    {
        return _currentUser.IsAdmin || _currentUser.UserId == createdByUserId;
    }
}
