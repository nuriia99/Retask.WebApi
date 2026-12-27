namespace Retask.Web.Models;

public sealed record DailyCompletionDto(
    int Id,
    int TaskItemId,
    string TaskTitle,
    DateTime CompletedAt,
    bool WasCompleted,
    string? Notes);
