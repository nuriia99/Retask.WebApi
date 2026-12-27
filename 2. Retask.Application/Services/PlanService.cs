using Retask.Application.DTOs.Requests.Plan;
using Retask.Application.DTOs.Responses.Plan;
using Retask.Application.DTOs.Responses.Task;
using Retask.Application.Interfaces;
using Retask.Application.Mappers;
using Retask.Domain.Entities;
using Retask.Domain.Repositories;
using Retask.XCutting.HandleErrors;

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

    public async Task<OperationResult<PlanResponse>> GetDailyPlanAsync(int availableMinutes, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return OperationResult<PlanResponse>.Failure(Errors.Unauthenticated);
        }

        var today = DateTime.UtcNow.Date;
        var dueTasks = await _taskRepository.GetDueTasksAsync(today, userId.Value, cancellationToken);

        var sorted = dueTasks
            .OrderBy(t => t.Priority)
            .ThenBy(t => t.EstimatedMinutes)
            .ToList();

        var planned = new List<PlannedTaskDto>();
        var remaining = availableMinutes;

        foreach (var task in sorted)
        {
            if (task.EstimatedMinutes <= remaining)
            {
                planned.Add(task.ToPlannedDto());
                remaining -= task.EstimatedMinutes;
            }
        }

        var totalPlanned = availableMinutes - remaining;

        return OperationResult<PlanResponse>.Success(new PlanResponse(availableMinutes, totalPlanned, planned));
    }

    public async Task<OperationResult> MarkCompletionAsync(MarkCompletionRequest request, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return OperationResult.Failure(Errors.Unauthenticated);
        }

        var task = await _taskRepository.GetByIdAsync(request.TaskItemId, cancellationToken);
        if (task is null)
        {
            return OperationResult.Failure(Errors.TaskNotFound);
        }

        if (!_currentUser.CanAccess(task.CreatedByUserId))
        {
            return OperationResult.Failure(Errors.Forbidden);
        }

        var completion = new TaskCompletion
        {
            TaskItemId = request.TaskItemId,
            WasCompleted = request.WasCompleted,
            Notes = request.Notes,
            CompletedAt = DateTime.UtcNow
        };

        await _completionRepository.AddAsync(completion, cancellationToken);

        if (request.WasCompleted)
        {
            task.LastCompletedDate = DateTime.UtcNow;
            await _taskRepository.UpdateAsync(task, cancellationToken);
        }

        return OperationResult.Success();
    }

    public async Task<OperationResult<List<DailyCompletionDto>>> GetHistoryAsync(DateTime? date, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return OperationResult<List<DailyCompletionDto>>.Failure(Errors.Unauthenticated);
        }

        var requestedDate = date ?? DateTime.UtcNow;
        var day = DateTime.SpecifyKind(requestedDate.Date, DateTimeKind.Utc);
        var completions = await _completionRepository.GetByDateAsync(day, userId.Value, cancellationToken);

        return OperationResult<List<DailyCompletionDto>>.Success(
            completions.Select(c => c.ToDailyCompletionDto()).ToList());
    }
}
