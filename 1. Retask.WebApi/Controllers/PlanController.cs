using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Retask.Application.DTOs.Requests.Plan;
using Retask.Application.DTOs.Responses.Plan;
using Retask.Application.Interfaces;
using Retask.XCutting.HandleErrors;

namespace Retask.WebApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class PlanController : ControllerBase
{
    private readonly IPlanService _planService;

    public PlanController(IPlanService planService)
    {
        _planService = planService;
    }

    [HttpPost]
    public Task<OperationResult<PlanResponse>> GetPlan([FromBody] PlanRequest request, CancellationToken cancellationToken)
    {
        return _planService.GetDailyPlanAsync(request.AvailableMinutes, cancellationToken);
    }

    [HttpPost("complete")]
    public Task<OperationResult> MarkCompletion([FromBody] MarkCompletionRequest request, CancellationToken cancellationToken)
    {
        return _planService.MarkCompletionAsync(request, cancellationToken);
    }

    [HttpGet("history")]
    public Task<OperationResult<List<DailyCompletionDto>>> GetHistory([FromQuery] DateTime? date, CancellationToken cancellationToken)
    {
        return _planService.GetHistoryAsync(date, cancellationToken);
    }
}
