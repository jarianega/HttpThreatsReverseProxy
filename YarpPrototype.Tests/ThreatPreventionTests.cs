using Microsoft.AspNetCore.Http;
using NSubstitute;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using YarpPrototype.Extractors.Request;
using YarpPrototype.Middleware;

namespace YarpPrototype.Tests;

[Collection("MlModelCollection")]
public class ThreatPreventionTests
{
    [Fact]
    public async Task ThreatPreventionMiddleware_SafeRequestInput_MlModelReturnsNormAndCallsNext()
    {
        // Arrange
        var wasNextCalled = false;
        RequestDelegate fakeNext = async context => { wasNextCalled = true; };

        var fakeHttpContext = Substitute.For<HttpContext>();
        var fakeTextExtractor = Substitute.For<IRequestTextExtractor>();
        var mlMiddleware = new ThreatPreventionMiddleware(fakeNext, new[] { fakeTextExtractor });

        fakeTextExtractor.ExtractDataAsync(fakeHttpContext.Request).Returns(new[] { "hello", "world" }.ToAsyncEnumerable());

        // Act
        await mlMiddleware.InvokeAsync(fakeHttpContext);

        // Assert
        Assert.True(wasNextCalled);
    }

    [Fact]
    public async Task ThreatPreventionMiddleware_UnsafeRequestInput_MlModelReturnsAnormAndLogs()
    {
        // Arrange
        var wasNextCalled = false;
        RequestDelegate fakeNext = async context => { wasNextCalled = true; };

        var fakeHttpContext = Substitute.For<HttpContext>();
        var fakeTextExtractor = Substitute.For<IRequestTextExtractor>();
        var mlMiddleware = new ThreatPreventionMiddleware(fakeNext, new[] { fakeTextExtractor });

        fakeTextExtractor.ExtractDataAsync(fakeHttpContext.Request).Returns(new[] { "hello", "<script>" }.ToAsyncEnumerable());

        // Act
        await mlMiddleware.InvokeAsync(fakeHttpContext);

        // Assert
        Assert.False(wasNextCalled);
    }
}
