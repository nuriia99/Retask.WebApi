using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using Retask.Infrastructure.Authentication;
using Retask.Infrastructure.Configuration;

namespace Retask.Infrastructure.Tests.Configuration;

public class ConfigurationExtensionTests
{
    [Fact]
    public void AddInfrastructure_RegistersDatabaseHealthCheck()
    {
        using var provider = BuildProvider(ValidValues());

        var options = provider.GetRequiredService<IOptions<HealthCheckServiceOptions>>().Value;

        options.Registrations.Should().ContainSingle(r =>
            r.Name == ConfigurationExtension.DatabaseHealthCheckName);
    }

    [Fact]
    public void AddInfrastructure_BindsJwtSettings()
    {
        using var provider = BuildProvider(ValidValues());

        var settings = provider.GetRequiredService<IOptions<JwtSettings>>().Value;

        settings.Key.Should().Be("test-signing-key-that-is-long-enough-for-hs256");
        settings.Issuer.Should().Be("Retask.Tests");
        settings.Audience.Should().Be("Retask.Tests");
        settings.AccessTokenMinutes.Should().Be(15);
        settings.RefreshTokenExpiresDays.Should().Be(30);
    }

    [Theory]
    [InlineData("Jwt:Key", "short")]
    [InlineData("Jwt:Issuer", "")]
    [InlineData("Jwt:Audience", "")]
    [InlineData("Jwt:AccessTokenMinutes", "0")]
    [InlineData("Jwt:RefreshTokenExpiresDays", "0")]
    public void AddInfrastructure_WithInvalidJwtSetting_ThrowsValidationException(string key, string value)
    {
        var values = ValidValues();
        values[key] = value;
        using var provider = BuildProvider(values);

        var act = () => provider.GetRequiredService<IOptions<JwtSettings>>().Value;

        act.Should().Throw<OptionsValidationException>();
    }

    private static ServiceProvider BuildProvider(Dictionary<string, string?> values)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(values)
            .Build();

        var services = new ServiceCollection();
        services.AddInfrastructure(configuration);
        return services.BuildServiceProvider();
    }

    private static Dictionary<string, string?> ValidValues()
    {
        return new Dictionary<string, string?>
        {
            ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=retask_tests",
            ["Jwt:Key"] = "test-signing-key-that-is-long-enough-for-hs256",
            ["Jwt:Issuer"] = "Retask.Tests",
            ["Jwt:Audience"] = "Retask.Tests",
            ["Jwt:AccessTokenMinutes"] = "15",
            ["Jwt:RefreshTokenExpiresDays"] = "30"
        };
    }
}
