using Retask.Application.DTOs.Requests.Plan;
using Retask.Application.DTOs.Responses.Plan;

namespace Retask.Application.Interfaces;

public interface IPlanService
{
    Task<PlanResponse> GetDailyPlanAsync(int availableMinutes);
    Task<bool> MarkCompletionAsync(MarkCompletionRequest request);
}
