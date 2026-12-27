using System.ComponentModel.DataAnnotations;

namespace Retask.Application.DTOs.Requests.Plan;

public record PlanRequest
{
    [Range(0, int.MaxValue)]
    public int AvailableMinutes { get; init; }
}
