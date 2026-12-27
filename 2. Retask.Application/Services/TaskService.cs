using Retask.Application.DTOs.Requests.Task;
using Retask.Application.DTOs.Responses.Task;
using Retask.Application.Interfaces;
using Retask.Application.Mappers;
using Retask.Domain.Entities;
using Retask.Domain.Repositories;
using Retask.XCutting.HandleErrors;

namespace Retask.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskItemRepository _taskRepository;
    private readonly ICurrentUserService _currentUser;

    public TaskService(ITaskItemRepository taskRepository, ICurrentUserService currentUser)
    {
        _taskRepository = taskRepository;
        _currentUser = currentUser;
    }

    public async Task<List<TaskDto>> GetAllAsync()
    {
        var tasks = await _taskRepository.GetAllByUserIdAsync(_currentUser.UserId!.Value);
        return tasks.Select(t => t.ToDto()).ToList();
    }

    public async Task<OperationResult<TaskDto>> GetByIdAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null)
        {
            return OperationResult<TaskDto>.Failure(Errors.TaskNotFound);
        }

        if (!IsOwnerOrAdmin(task.CreatedByUserId))
        {
            return OperationResult<TaskDto>.Failure(Errors.Forbidden);
        }

        return OperationResult<TaskDto>.Success(task.ToDto());
    }

    public async Task<List<TaskDto>> GetByProjectIdAsync(int projectId)
    {
        var tasks = await _taskRepository.GetByProjectIdAsync(projectId);
        return tasks
            .Where(t => IsOwnerOrAdmin(t.CreatedByUserId))
            .Select(t => t.ToDto())
            .ToList();
    }

    public async Task<OperationResult<TaskDto>> CreateAsync(CreateTaskRequest request)
    {
        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            EstimatedMinutes = request.EstimatedMinutes,
            RecurrenceDays = request.RecurrenceDays,
            Priority = request.Priority,
            ProjectId = request.ProjectId,
            CreatedByUserId = _currentUser.UserId!.Value
        };

        var created = await _taskRepository.AddAsync(task);
        return OperationResult<TaskDto>.Success(created.ToDto());
    }

    public async Task<OperationResult> UpdateAsync(int id, UpdateTaskRequest request)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null)
        {
            return OperationResult.Failure(Errors.TaskNotFound);
        }

        if (!IsOwnerOrAdmin(task.CreatedByUserId))
        {
            return OperationResult.Failure(Errors.Forbidden);
        }

        task.Title = request.Title;
        task.Description = request.Description;
        task.EstimatedMinutes = request.EstimatedMinutes;
        task.RecurrenceDays = request.RecurrenceDays;
        task.Priority = request.Priority;
        task.ProjectId = request.ProjectId;
        task.IsActive = request.IsActive;

        await _taskRepository.UpdateAsync(task);
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null)
        {
            return OperationResult.Failure(Errors.TaskNotFound);
        }

        if (!IsOwnerOrAdmin(task.CreatedByUserId))
        {
            return OperationResult.Failure(Errors.Forbidden);
        }

        await _taskRepository.DeleteAsync(id);
        return OperationResult.Success();
    }

    private bool IsOwnerOrAdmin(int createdByUserId)
    {
        return _currentUser.IsAdmin || _currentUser.UserId == createdByUserId;
    }
}
