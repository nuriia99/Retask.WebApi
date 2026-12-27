using Retask.Application.DTOs.Requests.Common;
using Retask.Application.DTOs.Requests.Task;
using Retask.Application.DTOs.Responses.Common;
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
    private readonly IProjectRepository _projectRepository;
    private readonly ITaskCompletionRepository _completionRepository;
    private readonly ICurrentUserService _currentUser;

    public TaskService(
        ITaskItemRepository taskRepository,
        IProjectRepository projectRepository,
        ITaskCompletionRepository completionRepository,
        ICurrentUserService currentUser)
    {
        _taskRepository = taskRepository;
        _projectRepository = projectRepository;
        _completionRepository = completionRepository;
        _currentUser = currentUser;
    }

    public async Task<OperationResult<PagedResult<TaskDto>>> GetAllAsync(PaginationQuery query, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return OperationResult<PagedResult<TaskDto>>.Failure(Errors.Unauthenticated);
        }

        var (tasks, totalCount) = await _taskRepository.GetPagedByUserIdAsync(
            userId.Value,
            query.Page,
            query.PageSize,
            cancellationToken);

        return OperationResult<PagedResult<TaskDto>>.Success(new PagedResult<TaskDto>(
            tasks.Select(t => t.ToDto()).ToList(),
            query.Page,
            query.PageSize,
            totalCount));
    }

    public async Task<OperationResult<TaskDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return OperationResult<TaskDto>.Failure(Errors.Unauthenticated);
        }

        var task = await _taskRepository.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return OperationResult<TaskDto>.Failure(Errors.TaskNotFound);
        }

        if (!_currentUser.CanAccess(task.CreatedByUserId))
        {
            return OperationResult<TaskDto>.Failure(Errors.Forbidden);
        }

        return OperationResult<TaskDto>.Success(task.ToDto());
    }

    public async Task<OperationResult<List<TaskDto>>> GetByProjectIdAsync(int projectId, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return OperationResult<List<TaskDto>>.Failure(Errors.Unauthenticated);
        }

        var project = await _projectRepository.GetByIdAsync(projectId, cancellationToken);
        if (project is null)
        {
            return OperationResult<List<TaskDto>>.Failure(Errors.ProjectNotFound);
        }

        if (!_currentUser.CanAccess(project.CreatedByUserId))
        {
            return OperationResult<List<TaskDto>>.Failure(Errors.Forbidden);
        }

        var tasks = await _taskRepository.GetByProjectIdAsync(projectId, cancellationToken);
        return OperationResult<List<TaskDto>>.Success(tasks.Select(t => t.ToDto()).ToList());
    }

    public async Task<OperationResult<List<TaskCompletionDto>>> GetCompletionsAsync(int taskId, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return OperationResult<List<TaskCompletionDto>>.Failure(Errors.Unauthenticated);
        }

        var task = await _taskRepository.GetByIdAsync(taskId, cancellationToken);
        if (task is null)
        {
            return OperationResult<List<TaskCompletionDto>>.Failure(Errors.TaskNotFound);
        }

        if (!_currentUser.CanAccess(task.CreatedByUserId))
        {
            return OperationResult<List<TaskCompletionDto>>.Failure(Errors.Forbidden);
        }

        var completions = await _completionRepository.GetByTaskItemIdAsync(taskId, cancellationToken);
        return OperationResult<List<TaskCompletionDto>>.Success(completions.Select(c => c.ToDto()).ToList());
    }

    public async Task<OperationResult<TaskDto>> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        if (userId is null)
        {
            return OperationResult<TaskDto>.Failure(Errors.Unauthenticated);
        }

        var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
        {
            return OperationResult<TaskDto>.Failure(Errors.ProjectNotFound);
        }

        if (!_currentUser.CanAccess(project.CreatedByUserId))
        {
            return OperationResult<TaskDto>.Failure(Errors.Forbidden);
        }

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            EstimatedMinutes = request.EstimatedMinutes,
            RecurrenceDays = request.RecurrenceDays,
            Priority = request.Priority,
            ProjectId = request.ProjectId,
            CreatedByUserId = userId.Value
        };

        var created = await _taskRepository.AddAsync(task, cancellationToken);
        return OperationResult<TaskDto>.Success(created.ToDto(project.Name));
    }

    public async Task<OperationResult> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return OperationResult.Failure(Errors.Unauthenticated);
        }

        var task = await _taskRepository.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return OperationResult.Failure(Errors.TaskNotFound);
        }

        if (!_currentUser.CanAccess(task.CreatedByUserId))
        {
            return OperationResult.Failure(Errors.Forbidden);
        }

        var project = await _projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);
        if (project is null)
        {
            return OperationResult.Failure(Errors.ProjectNotFound);
        }

        if (!_currentUser.CanAccess(project.CreatedByUserId))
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

        await _taskRepository.UpdateAsync(task, cancellationToken);
        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated)
        {
            return OperationResult.Failure(Errors.Unauthenticated);
        }

        var task = await _taskRepository.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return OperationResult.Failure(Errors.TaskNotFound);
        }

        if (!_currentUser.CanAccess(task.CreatedByUserId))
        {
            return OperationResult.Failure(Errors.Forbidden);
        }

        await _taskRepository.DeleteAsync(id, cancellationToken);
        return OperationResult.Success();
    }
}
