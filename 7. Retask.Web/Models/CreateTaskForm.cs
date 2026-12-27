using System.ComponentModel.DataAnnotations;

namespace Retask.Web.Models;

public sealed class CreateTaskForm
{
    [Required, StringLength(300)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Range(1, 1440)]
    public int EstimatedMinutes { get; set; } = 30;

    [Range(1, 365)]
    public int RecurrenceDays { get; set; } = 1;

    public Priority Priority { get; set; } = Priority.Medium;

    [Range(1, int.MaxValue, ErrorMessage = "Select a project.")]
    public int ProjectId { get; set; }
}
