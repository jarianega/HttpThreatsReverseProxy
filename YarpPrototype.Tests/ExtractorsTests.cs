using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using NSubstitute;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace YarpPrototype.Tests;

public class ExtractorsTests
{
    [Fact]
    public void ExtractBody_WithJsonContentType_ReturnsJsonBodyAsStrings()
    {
        // Arrange: Create a mock of HttpRequest
        var fakeRequest = Substitute.For<HttpRequest>();
        var headers = new HeaderDictionary { { "Content-Type", "application/json" } };
        fakeRequest.Headers.Returns(headers);

        var jsonBody = "{\"key\": \"value\"}";
        var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonBody));
        fakeRequest.Body.Returns(memoryStream);

        // Create an instance of MlMiddleware
        var middleware = new MlMiddleware(null); // Pass null for the RequestDelegate since it's not used here

        // Act: Call the ExtractText() method with the mock request
        var textSamples = middleware.ExtractText(fakeRequest);

        // Assert: Verify that ExtractText() extracts the JSON body correctly
        Assert.Contains("value", textSamples);
    }

    [Fact]
    public void ExtractBody_WithXmlContentType_ReturnsXmlBodyAsStrings()
    {
        // Arrange: Create a mock of HttpRequest
        var fakeRequest = Substitute.For<HttpRequest>();
        var headers = new HeaderDictionary { { "Content-Type", "application/xml" } };
        fakeRequest.Headers.Returns(headers);

        var xmlBody = "<data>Some XML data</data>";
        var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(xmlBody));
        fakeRequest.Body.Returns(memoryStream);

        // Create an instance of MlMiddleware
        var middleware = new MlMiddleware(null); // Pass null for the RequestDelegate since it's not used here

        // Act: Call the ExtractText() method with the mock request
        var textSamples = middleware.ExtractText(fakeRequest);

        // Assert: Verify that ExtractText() extracts the JSON body correctly
        Assert.Contains("Some XML data", textSamples);
    }

    [Fact]
    public void ExtractBody_WithoutContentType_ReturnsRawBodyAsStrings()
    {
        // Arrange: Create a mock of HttpRequest
        var fakeRequest = Substitute.For<HttpRequest>();

        var rawBody = "raw data";
        var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(rawBody));
        fakeRequest.Body.Returns(memoryStream);

        // Create an instance of MlMiddleware
        var middleware = new MlMiddleware(null); // Pass null for the RequestDelegate since it's not used here

        // Act: Call the ExtractText() method with the mock request
        var textSamples = middleware.ExtractText(fakeRequest);

        // Assert: Verify that ExtractText() extracts the JSON body correctly
        Assert.Contains("Some XML data", textSamples);
    }

    [Fact]
    public void ExtractHeaders_ReturnsHeadersAsStrings()
    {
        // Arrange: Create a mock of HttpRequest
        var fakeRequest = Substitute.For<HttpRequest>();
        var headers = new HeaderDictionary { { "Content-Type", "application/json" } };
        fakeRequest.Headers.Returns(headers);

        // Create an instance of MlMiddleware
        var middleware = new MlMiddleware(null); // Pass null for the RequestDelegate since it's not used here

        // Act: Call the ExtractText() method with the mock request
        var textSamples = middleware.ExtractText(fakeRequest);

        // Assert: Verify that ExtractText() extracts the JSON body correctly
        Assert.Contains("application/json", textSamples);
    }

    [Fact]
    public void ExtractRoute_Segements_ReturnsSegmentsAsStrings()
    {
        // Arrange: Create a mock of HttpRequest
        var fakeRequest = Substitute.For<HttpRequest>();
        var segments = new PathString("/example/foo/bar");
        fakeRequest.Path.Returns(segments);

        // Create an instance of MlMiddleware
        var middleware = new MlMiddleware(null); // Pass null for the RequestDelegate since it's not used here

        // Act: Call the ExtractText() method with the mock request
        var textSamples = middleware.ExtractText(fakeRequest);

        // Assert: Verify that ExtractText() extracts the JSON body correctly
        Assert.Contains("example", textSamples);
    }

    [Fact]
    public void ExtractRoute_Parameters_ReturnsParametersAsStrings()
    {
        // Arrange: Create a mock of HttpRequest
        var fakeRequest = Substitute.For<HttpRequest>();
        var dictionary = new Dictionary<string, StringValues>() { { "id", new StringValues("123456789")} };
        var parameters = new QueryCollection(dictionary);
        fakeRequest.Query.Returns(parameters);

        // Create an instance of MlMiddleware
        var middleware = new MlMiddleware(null); // Pass null for the RequestDelegate since it's not used here

        // Act: Call the ExtractText() method with the mock request
        var textSamples = middleware.ExtractText(fakeRequest);

        // Assert: Verify that ExtractText() extracts the JSON body correctly
        Assert.Contains("123456789", textSamples);
    }
}
