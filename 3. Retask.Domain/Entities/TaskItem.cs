using Retask.Domain.Enums;

namespace Retask.Domain.Entities;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int EstimatedMinutes { get; set; }
    public int RecurrenceDays { get; set; } = 1;
    public Priority Priority { get; set; } = Priority.Medium;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastCompletedDate { get; set; }

    public int ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public int CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;

    public ICollection<TaskCompletion> Completions { get; set; } = new List<TaskCompletion>();

    public bool IsDueToday(DateTime today)
    {
        if (!IsActive) return false;
        if (LastCompletedDate is null) return true;
        return (today - LastCompletedDate.Value).TotalDays >= RecurrenceDays;
    }
}
