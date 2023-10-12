using Microsoft.AspNetCore.Http;
using NSubstitute;
using System.Threading.Tasks;
using Xunit;
using YarpPrototype.Extractors.Request;

namespace YarpPrototype.Tests;

public class MiddlewareTests
{
    [Fact]
    public async Task MlMiddleware_SafeRequestInput_MlModelReturnsNormAndCallsNext()
    {
        // Arrange
        var wasNextCalled = false;
        RequestDelegate fakeNext = async context => { wasNextCalled = true; };

        var fakeHttpContext = Substitute.For<HttpContext>();
        var fakeTextExtractor = Substitute.For<IRequestTextExtractor>();
        var mlMiddleware = new MlMiddleware(fakeNext, new[] { fakeTextExtractor });

        fakeTextExtractor.ExtractData(fakeHttpContext.Request).Returns(new[] { "hello", "world" });

        // Act
        await mlMiddleware.InvokeAsync(fakeHttpContext);

        // Assert
        Assert.True(wasNextCalled);
    }

    [Fact]
    public async Task MlMiddleware_UnsafeRequestInput_MlModelReturnsAnormAndLogs()
    {
        // Arrange
        var wasNextCalled = false;
        RequestDelegate fakeNext = async context => { wasNextCalled = true; };

        var fakeHttpContext = Substitute.For<HttpContext>();
        var fakeTextExtractor = Substitute.For<IRequestTextExtractor>();
        var mlMiddleware = new MlMiddleware(fakeNext, new[] { fakeTextExtractor });

        fakeTextExtractor.ExtractData(fakeHttpContext.Request).Returns(new[] { "hello", "<script>" });

        // Act
        await mlMiddleware.InvokeAsync(fakeHttpContext);

        // Assert
        Assert.False(wasNextCalled);
    }

    [Fact]
    public void YarpMiddleware_SafeRequest_ForwardsRequest()
    {

    }

    [Fact]
    public void YarpMiddleware_UnsafeRequest_DoesNotForwardsRequest()
    {

    }
}
