using Retask.Application.DTOs.Responses.Task;

namespace Retask.Application.DTOs.Responses.Plan;

public record PlanResponse(
    int TotalMinutesAvailable,
    int TotalMinutesPlanned,
    List<PlannedTaskDto> Tasks);
