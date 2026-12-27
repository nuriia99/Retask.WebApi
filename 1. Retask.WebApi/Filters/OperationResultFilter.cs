using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.WebUtilities;
using Retask.XCutting.HandleErrors;

namespace Retask.WebApi.Filters;

public sealed class OperationResultFilter : IResultFilter
{
    private const string ProblemJsonContentType = "application/problem+json";

    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is not ObjectResult { Value: OperationResult result })
        {
            return;
        }

        if (result.IsFailure)
        {
            var problemResult = ToProblemDetailsResult(result.Error!);
            ((ProblemDetails)problemResult.Value!).Instance = context.HttpContext.Request.Path;
            context.Result = problemResult;
            return;
        }

        context.Result = result.HasValue
            ? new ObjectResult(result.UntypedValue) { StatusCode = StatusCodes.Status200OK }
            : new NoContentResult();
    }

    public void OnResultExecuted(ResultExecutedContext context)
    {
    }

    public static ObjectResult ToProblemDetailsResult(Error error)
    {
        var statusCode = MapStatusCode(error.Type);
        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = ReasonPhrases.GetReasonPhrase(statusCode),
            Detail = error.Description
        };
        problemDetails.Extensions["code"] = error.Code;

        var result = new ObjectResult(problemDetails) { StatusCode = statusCode };
        result.ContentTypes.Add(ProblemJsonContentType);
        return result;
    }

    public static int MapStatusCode(ErrorType errorType)
    {
        return errorType switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };
    }
}
