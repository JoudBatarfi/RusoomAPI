using Rusoom.Common.Results;
namespace Rusoom.Tests;

public class ErrorTests
{
    [Fact]
    public void Constructor_ValidArguments_CreatesError()
    {
        // Arrange
        string code = "EmailAlreadyExists";
        string message = "This email is already registered.";
        ErrorType errorType = ErrorType.Conflict;

        // Act
        var error = new Error(code, message, errorType);

        // Assert
        Assert.Equal(code, error.Code);
        Assert.Equal(message, error.Message);
        Assert.Equal(errorType, error.ErrorType);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_InvalidCode_ThrowsArgumentException(string? code)
    {
        // Arrange
        string message = "This email is already registered.";

        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() => new Error(code!, message, ErrorType.Conflict));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Constructor_InvalidMessage_ThrowsArgumentException(string? message)
    {
        // Arrange
        string code = "EmailAlreadyExists";

        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() => new Error(code, message!, ErrorType.Conflict));
    }
}
