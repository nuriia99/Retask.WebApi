namespace Retask.Application.DTOs.Requests.Plan;

public record MarkCompletionRequest(int TaskItemId, bool WasCompleted, string? Notes);
