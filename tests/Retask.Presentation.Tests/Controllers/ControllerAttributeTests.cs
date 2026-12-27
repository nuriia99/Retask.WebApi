using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using Retask.Extensions;
using Retask.WebApi.Controllers;

namespace Retask.Presentation.Tests.Controllers;

public class ControllerAttributeTests
{
    [Fact]
    public void AuthController_HasAuthRateLimitingPolicy()
    {
        var attribute = typeof(AuthController).GetCustomAttribute<EnableRateLimitingAttribute>();

        attribute.Should().NotBeNull();
        attribute!.PolicyName.Should().Be(RateLimitingExtensions.AuthPolicyName);
    }

    [Theory]
    [InlineData(typeof(ProjectsController))]
    [InlineData(typeof(TasksController))]
    [InlineData(typeof(PlanController))]
    public void ResourceControllers_RequireAuthorization(Type controllerType)
    {
        controllerType.GetCustomAttribute<AuthorizeAttribute>().Should().NotBeNull();
    }
}
