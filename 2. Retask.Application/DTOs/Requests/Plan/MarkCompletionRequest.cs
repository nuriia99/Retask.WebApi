using System.ComponentModel.DataAnnotations;

namespace Retask.Application.DTOs.Requests.Plan;

public record MarkCompletionRequest
{
    [Range(1, int.MaxValue)]
    public int TaskItemId { get; init; }

    public bool WasCompleted { get; init; }

    [StringLength(1000)]
    public string? Notes { get; init; }
}
