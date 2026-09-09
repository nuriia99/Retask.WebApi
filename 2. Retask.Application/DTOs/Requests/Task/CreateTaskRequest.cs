using Retask.Domain.Enums;

namespace Retask.Application.DTOs.Requests.Task;

public record CreateTaskRequest(
    string Title,
    string? Description,
    int EstimatedMinutes,
    int RecurrenceDays,
    Priority Priority,
    int ProjectId);
