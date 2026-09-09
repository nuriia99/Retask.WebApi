namespace Retask.Domain.Entities;

public class TaskCompletion
{
    public int Id { get; set; }
    public int TaskItemId { get; set; }
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    public bool WasCompleted { get; set; }
    public string? Notes { get; set; }

    public TaskItem TaskItem { get; set; } = null!;
}
