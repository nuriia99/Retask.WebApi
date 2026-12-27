using System.ComponentModel.DataAnnotations;
using Retask.Domain.Enums;

namespace Retask.Application.DTOs.Requests.Task;

public record UpdateTaskRequest
{
    [Required, StringLength(300)]
    public required string Title { get; init; }

    [StringLength(2000)]
    public string? Description { get; init; }

    [Range(1, 1440)]
    public int EstimatedMinutes { get; init; }

    [Range(1, 365)]
    public int RecurrenceDays { get; init; }

    [EnumDataType(typeof(Priority))]
    public Priority Priority { get; init; }

    [Range(1, int.MaxValue)]
    public int ProjectId { get; init; }

    public bool IsActive { get; init; }
}
