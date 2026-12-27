using Retask.Application.DTOs.Requests.Plan;
using Retask.Application.DTOs.Responses.Plan;
using Retask.XCutting.HandleErrors;

namespace Retask.Application.Interfaces;

public interface IPlanService
{
    Task<OperationResult<PlanResponse>> GetDailyPlanAsync(int availableMinutes, CancellationToken cancellationToken = default);

    Task<OperationResult> MarkCompletionAsync(MarkCompletionRequest request, CancellationToken cancellationToken = default);

    Task<OperationResult<List<DailyCompletionDto>>> GetHistoryAsync(DateTime? date, CancellationToken cancellationToken = default);
}
