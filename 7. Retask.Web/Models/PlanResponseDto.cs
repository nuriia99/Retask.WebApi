namespace Retask.Web.Models;

public sealed record PlanResponseDto(int TotalMinutesAvailable, int TotalMinutesPlanned, List<PlannedTaskDto> Tasks);
