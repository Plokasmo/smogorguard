using Smogorguard.Core.Models;
using Xunit;

namespace Smogorguard.Tests;

public sealed class OperationResultTests
{
    [Fact]
    public void SuccessFactoryCreatesSuccessfulResult()
    {
        var result = OperationResult.Success("done");

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
        Assert.Equal("done", result.Message);
    }

    [Fact]
    public void FailureFactoryCreatesFailedResult()
    {
        var exception = new InvalidOperationException("sample");

        var result = OperationResult.Failure("failed", exception);

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal("failed", result.Message);
        Assert.Same(exception, result.Exception);
    }

    [Fact]
    public void GenericSuccessCarriesValue()
    {
        var result = OperationResult<int>.Success(42);

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }
}
