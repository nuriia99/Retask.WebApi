namespace Retask.Web.Models;

public sealed record PlannedTaskDto(
    int Id,
    string Title,
    string? Description,
    int EstimatedMinutes,
    Priority Priority,
    string ProjectName);
