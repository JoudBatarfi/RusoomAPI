using Rusoom.Common.Results;

namespace Rusoom.Tests;

public class ResultTests
{ // MethodName_Scenario_ExpectedBehavior

    [Fact]
    public void Ok_DataNull_ThrowsArgumentNullException()
    {
        // Arrange
        string? response = null;


        // Act & Assert
        Assert.Throws <ArgumentNullException>(() => Result<string>.Ok(response!));
    }

    [Fact]
    public void Fail_ErrorNull_ThrowsArgumentNullException()
    {
        // Arrange
        Error? error = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => Result<string>.Fail(error!));
    }

    [Fact]
    public void Ok_ValidData_ReturnsSuccessfulResult()
    {
        // Arrange
        string data = "Test data";

        // Act
        var result = Result<string>.Ok(data);

        // Assert
        Assert.True(result.Success);
        Assert.Null(result.Error);
        Assert.Equal(data, result.Data);
    }

    [Fact]
    public void Fail_ValidError_ReturnsFailedResult()
    {
        // Arrange
        Error error = new Error("Test.Error", "Test error message.", ErrorType.Failure);

        // Act
        var result = Result<string>.Fail(error);

        // Assert
        Assert.False(result.Success);
        Assert.Same(error, result.Error);
        Assert.Null(result.Data);
    }

}
