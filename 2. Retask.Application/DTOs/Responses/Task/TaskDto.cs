using Retask.Domain.Enums;

namespace Retask.Application.DTOs.Responses.Task;

public record TaskDto(
    int Id,
    string Title,
    string? Description,
    int EstimatedMinutes,
    int RecurrenceDays,
    Priority Priority,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? LastCompletedDate,
    int ProjectId,
    string ProjectName);
