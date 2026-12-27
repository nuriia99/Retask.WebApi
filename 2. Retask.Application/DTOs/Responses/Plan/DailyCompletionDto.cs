namespace Retask.Application.DTOs.Responses.Plan;

public record DailyCompletionDto(
    int Id,
    int TaskItemId,
    string TaskTitle,
    DateTime CompletedAt,
    bool WasCompleted,
    string? Notes);
