using Retask.Application.DTOs.Responses.Task;
using Retask.Application.DTOs.Requests.Task;
using Retask.Application.Interfaces;
using Retask.Application.Mappers;
using Retask.Domain.Entities;
using Retask.Domain.Repositories;

namespace Retask.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskItemRepository _taskRepository;

    public TaskService(ITaskItemRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<List<TaskDto>> GetAllAsync()
    {
        var tasks = await _taskRepository.GetAllAsync();
        return tasks.Select(t => t.ToDto()).ToList();
    }

    public async Task<TaskDto?> GetByIdAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        return task?.ToDto();
    }

    public async Task<List<TaskDto>> GetByProjectIdAsync(int projectId)
    {
        var tasks = await _taskRepository.GetByProjectIdAsync(projectId);
        return tasks.Select(t => t.ToDto()).ToList();
    }

    public async Task<TaskDto> CreateAsync(CreateTaskRequest request)
    {
        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            EstimatedMinutes = request.EstimatedMinutes,
            RecurrenceDays = request.RecurrenceDays,
            Priority = request.Priority,
            ProjectId = request.ProjectId
        };

        var created = await _taskRepository.AddAsync(task);
        return created.ToDto();
    }

    public async Task<bool> UpdateAsync(int id, UpdateTaskRequest request)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null) return false;

        task.Title = request.Title;
        task.Description = request.Description;
        task.EstimatedMinutes = request.EstimatedMinutes;
        task.RecurrenceDays = request.RecurrenceDays;
        task.Priority = request.Priority;
        task.ProjectId = request.ProjectId;
        task.IsActive = request.IsActive;

        await _taskRepository.UpdateAsync(task);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task is null) return false;

        await _taskRepository.DeleteAsync(id);
        return true;
    }
}
