using Microsoft.AspNetCore.Http;
using NSubstitute;
using Xunit;
using Yarp.ReverseProxy.Model;

namespace YarpPrototype;

public class MiddlewareTests
{
    [Fact]
    public void MlMiddleware_SafeRequestInput_MlModelReturnsNormAndCallsNext()
    {
        var yarp = Substitute.For<ReverseProxyApplicationBuilder>();
        var next = Substitute.For<RequestDelegate>(yarp);
        var mlMiddleware = new MlMiddleware(next);
        mlMiddleware.Received();
        next.Received();
    }

    [Fact]
    public void YarpMiddleware_SafeRequest_ForwardsRequest()
    {

    }

    [Fact]
    public void MlMiddleware_UnsafeRequestInput_MlModelReturnsAnormAndLogs()
    {

    }

    [Fact]
    public void YarpMiddleware_UnsafeRequest_DoesNotForwardsRequest()
    {

    }
}
