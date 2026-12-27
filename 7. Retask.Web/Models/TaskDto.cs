namespace Retask.Web.Models;

public sealed record TaskDto(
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
