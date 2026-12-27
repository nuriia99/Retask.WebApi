using Retask.Web.Services;

namespace Retask.Web.Tests.Services;

public class ReturnUrlHelperTests
{
    [Theory]
    [InlineData(null, "/")]
    [InlineData("", "/")]
    [InlineData("   ", "/")]
    [InlineData("projects", "/")]
    [InlineData("https://evil.example", "/")]
    [InlineData("//evil.example", "/")]
    [InlineData("/\\evil.example", "/")]
    [InlineData("/projects?page=2", "/projects?page=2")]
    [InlineData("/tasks/5/completions", "/tasks/5/completions")]
    public void Normalize_ReturnsOnlyLocalPaths(string? input, string expected)
    {
        ReturnUrlHelper.Normalize(input).Should().Be(expected);
    }
}
