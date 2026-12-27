using Retask.Application.DTOs.Responses.Plan;
using Retask.Application.DTOs.Responses.Project;
using Retask.Application.DTOs.Responses.Task;
using Retask.Domain.Entities;

namespace Retask.Application.Mappers;

public static class MapperExtensions
{
    public static ProjectDto ToDto(this Project project)
    {
        return new ProjectDto(project.Id, project.Name, project.Description, project.CreatedAt);
    }

    public static TaskDto ToDto(this TaskItem task)
    {
        return task.ToDto(task.Project?.Name ?? string.Empty);
    }

    public static TaskDto ToDto(this TaskItem task, string projectName)
    {
        return new TaskDto(
            task.Id,
            task.Title,
            task.Description,
            task.EstimatedMinutes,
            task.RecurrenceDays,
            task.Priority,
            task.IsActive,
            task.CreatedAt,
            task.LastCompletedDate,
            task.ProjectId,
            projectName);
    }

    public static TaskCompletionDto ToDto(this TaskCompletion completion)
    {
        return new TaskCompletionDto(
            completion.Id,
            completion.TaskItemId,
            completion.CompletedAt,
            completion.WasCompleted,
            completion.Notes);
    }

    public static DailyCompletionDto ToDailyCompletionDto(this TaskCompletion completion)
    {
        return new DailyCompletionDto(
            completion.Id,
            completion.TaskItemId,
            completion.TaskItem?.Title ?? string.Empty,
            completion.CompletedAt,
            completion.WasCompleted,
            completion.Notes);
    }

    public static PlannedTaskDto ToPlannedDto(this TaskItem task)
    {
        return new PlannedTaskDto(
            task.Id,
            task.Title,
            task.Description,
            task.EstimatedMinutes,
            task.Priority,
            task.Project?.Name ?? string.Empty);
    }
}
