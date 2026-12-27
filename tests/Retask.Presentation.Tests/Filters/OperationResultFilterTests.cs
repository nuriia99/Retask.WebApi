using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Retask.WebApi.Filters;
using Retask.XCutting.HandleErrors;

namespace Retask.Presentation.Tests.Filters;

public class OperationResultFilterTests
{
    private readonly OperationResultFilter _sut = new();

    [Theory]
    [InlineData(ErrorType.Validation, StatusCodes.Status400BadRequest)]
    [InlineData(ErrorType.Unauthorized, StatusCodes.Status401Unauthorized)]
    [InlineData(ErrorType.Forbidden, StatusCodes.Status403Forbidden)]
    [InlineData(ErrorType.NotFound, StatusCodes.Status404NotFound)]
    [InlineData(ErrorType.Conflict, StatusCodes.Status409Conflict)]
    public void Failure_MapsErrorTypeToProblemDetails(ErrorType errorType, int expectedStatus)
    {
        var error = new Error(errorType, "sample.code", "Something went wrong.");
        var context = CreateContext(new ObjectResult(OperationResult.Failure(error)));

        _sut.OnResultExecuting(context);

        var result = context.Result.Should().BeOfType<ObjectResult>().Subject;
        result.StatusCode.Should().Be(expectedStatus);
        result.ContentTypes.Should().Contain("application/problem+json");

        var problem = result.Value.Should().BeOfType<ProblemDetails>().Subject;
        problem.Status.Should().Be(expectedStatus);
        problem.Title.Should().NotBeNullOrWhiteSpace();
        problem.Detail.Should().Be("Something went wrong.");
        problem.Instance.Should().Be("/api/test");
        problem.Extensions["code"].Should().Be("sample.code");
    }

    [Fact]
    public void GenericSuccess_ReturnsOkWithValue()
    {
        var context = CreateContext(new ObjectResult(OperationResult<string>.Success("ok")));

        _sut.OnResultExecuting(context);

        var result = context.Result.Should().BeOfType<ObjectResult>().Subject;
        result.StatusCode.Should().Be(StatusCodes.Status200OK);
        result.Value.Should().Be("ok");
    }

    [Fact]
    public void NonGenericSuccess_ReturnsNoContent()
    {
        var context = CreateContext(new ObjectResult(OperationResult.Success()));

        _sut.OnResultExecuting(context);

        context.Result.Should().BeOfType<NoContentResult>();
    }

    [Fact]
    public void NonOperationResultObject_IsNotModified()
    {
        var original = new ObjectResult(new[] { 1, 2, 3 });
        var context = CreateContext(original);

        _sut.OnResultExecuting(context);

        context.Result.Should().BeSameAs(original);
    }

    [Fact]
    public void NonObjectResult_IsNotModified()
    {
        var original = new EmptyResult();
        var context = CreateContext(original);

        _sut.OnResultExecuting(context);

        context.Result.Should().BeSameAs(original);
    }

    [Fact]
    public void MapStatusCode_WithUnknownErrorType_ReturnsInternalServerError()
    {
        OperationResultFilter.MapStatusCode((ErrorType)999).Should().Be(StatusCodes.Status500InternalServerError);
    }

    private static ResultExecutingContext CreateContext(IActionResult actionResult)
    {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Path = "/api/test";
        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());

        return new ResultExecutingContext(actionContext, [], actionResult, new object());
    }
}
