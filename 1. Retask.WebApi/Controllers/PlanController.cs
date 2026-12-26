using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using Retask.Application.DTOs.Requests.Plan;
using Retask.Application.DTOs.Responses.Plan;
using Retask.Application.Interfaces;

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
    public async Task<ActionResult<PlanResponse>> GetPlan([FromBody] PlanRequest request)
    {
        return Ok(await _planService.GetDailyPlanAsync(request.AvailableMinutes));
    }

    [HttpPost("complete")]
    public async Task<IActionResult> MarkCompletion([FromBody] MarkCompletionRequest request)
    {
        return await _planService.MarkCompletionAsync(request) ? Ok() : BadRequest("Task not found");
    }
}
