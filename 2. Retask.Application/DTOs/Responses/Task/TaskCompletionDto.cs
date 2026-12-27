namespace Retask.Application.DTOs.Responses.Task;

public record TaskCompletionDto(
    int Id,
    int TaskItemId,
    DateTime CompletedAt,
    bool WasCompleted,
    string? Notes);
