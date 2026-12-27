namespace Retask.Web.Models;

public sealed record MarkCompletionRequestDto(int TaskItemId, bool WasCompleted, string? Notes);
