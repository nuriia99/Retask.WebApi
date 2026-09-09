using Retask.Domain.Enums;

namespace Retask.Application.DTOs.Responses.Task;

public record PlannedTaskDto(
    int Id,
    string Title,
    string? Description,
    int EstimatedMinutes,
    Priority Priority,
    string ProjectName);
