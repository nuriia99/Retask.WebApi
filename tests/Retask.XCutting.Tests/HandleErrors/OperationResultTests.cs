using Retask.XCutting.HandleErrors;

namespace Retask.XCutting.Tests.HandleErrors;

public class OperationResultTests
{
    private static readonly Error SampleError = new(ErrorType.NotFound, "sample.not_found", "Sample not found.");

    [Fact]
    public void Success_IsSuccessfulWithoutError()
    {
        var result = OperationResult.Success();

        result.IsSuccess.Should().BeTrue();
        result.IsFailure.Should().BeFalse();
        result.Error.Should().BeNull();
        result.HasValue.Should().BeFalse();
        result.UntypedValue.Should().BeNull();
    }

    [Fact]
    public void Failure_CarriesError()
    {
        var result = OperationResult.Failure(SampleError);

        result.IsFailure.Should().BeTrue();
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SampleError);
    }

    [Fact]
    public void GenericSuccess_ExposesValueAndUntypedValue()
    {
        var result = OperationResult<int>.Success(42);

        result.IsSuccess.Should().BeTrue();
        result.Error.Should().BeNull();
        result.Value.Should().Be(42);
        result.HasValue.Should().BeTrue();
        result.UntypedValue.Should().Be(42);
    }

    [Fact]
    public void GenericFailure_CarriesErrorAndNoValue()
    {
        var result = OperationResult<string>.Failure(SampleError);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(SampleError);
        result.Value.Should().BeNull();
        result.HasValue.Should().BeFalse();
        result.UntypedValue.Should().BeNull();
    }

    [Fact]
    public void Errors_Catalog_ContainsExpectedTypesAndCodes()
    {
        Errors.Unauthenticated.Type.Should().Be(ErrorType.Unauthorized);
        Errors.Unauthenticated.Code.Should().Be("auth.unauthenticated");
        Errors.InvalidCredentials.Type.Should().Be(ErrorType.Unauthorized);
        Errors.InvalidCredentials.Code.Should().Be("auth.invalid_credentials");
        Errors.InvalidRefreshToken.Type.Should().Be(ErrorType.Unauthorized);
        Errors.InvalidRefreshToken.Code.Should().Be("auth.invalid_refresh_token");
        Errors.InvalidCurrentPassword.Type.Should().Be(ErrorType.Validation);
        Errors.InvalidCurrentPassword.Code.Should().Be("auth.invalid_current_password");
        Errors.EmailAlreadyExists.Type.Should().Be(ErrorType.Conflict);
        Errors.Forbidden.Type.Should().Be(ErrorType.Forbidden);
        Errors.ProjectNotFound.Type.Should().Be(ErrorType.NotFound);
        Errors.TaskNotFound.Type.Should().Be(ErrorType.NotFound);
    }

    [Fact]
    public void Error_Equality_UsesAllProperties()
    {
        var same = new Error(ErrorType.NotFound, "sample.not_found", "Sample not found.");
        var different = new Error(ErrorType.Conflict, "sample.not_found", "Sample not found.");

        SampleError.Should().Be(same);
        SampleError.Should().NotBe(different);
    }
}
