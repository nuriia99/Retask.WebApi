using Retask.Domain.Enums;

namespace Retask.Application.DTOs.Requests.Task;

public record UpdateTaskRequest(
    string Title,
    string? Description,
    int EstimatedMinutes,
    int RecurrenceDays,
    Priority Priority,
    int ProjectId,
    bool IsActive);
