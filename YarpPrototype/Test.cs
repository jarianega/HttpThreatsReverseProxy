using Microsoft.AspNetCore.Authorization.Infrastructure;
using Xunit;

namespace YarpPrototype;

public class Test
{
    HttpContext _httpContext;
    RequestDelegate _delegate;
    MlMiddleware _mlMiddleware;

    public Test(HttpContext httpContext, RequestDelegate requestDelegate, MlMiddleware mlMiddleware)
    {
        _httpContext = httpContext;
        _delegate = requestDelegate;
        _mlMiddleware = mlMiddleware;
    }

    [Fact]
    public void MlMiddleware_RequestInput_ExtractsDataCorrect()
    {
        // Arrange
        _httpContext.Request.Method = "POST";
        _httpContext.Request.Protocol = "http";
        _httpContext.Request.ContentType = "application/json";

        var data = "Hello World!!";
        var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(data));
        _httpContext.Request.Body = stream;
        _httpContext.Request.ContentLength = stream.Length;

        // Act
        var textSample = _mlMiddleware.ExtractText(_httpContext.Request);

        // Assert
        Assert.Contains(data, textSample);
    }

    [Fact]
    public void MlMiddleware_SafeRequestInput_MlModelReturnsNormAndCallsNext()
    {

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
