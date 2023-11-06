using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using NSubstitute;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using YarpPrototype.Extractors.Body;
using YarpPrototype.Extractors.Request;

namespace YarpPrototype.Tests;

public class ExtractorsTests
{
    [Fact]
    public async Task ExtractBody_JsonObjectKeyValue_ReturnsValue()
    {
        // Arrange
        var jsonBodyExtractor = new JsonBodyExtractor();
        var jsonBody = "{\"key\": \"value\"}";
        var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonBody));

        // Act
        using StreamReader reader = new StreamReader(memoryStream);
        var textSamples = await jsonBodyExtractor.ExtractBodyTextAsync(reader).ToArrayAsync();

        // Assert
        Assert.Contains("key", textSamples);
        Assert.Contains("value", textSamples);
    }

    [Fact]
    public async Task ExtractBody_XmlTag_ReturnsTagContents()
    {
        // Arrange
        var xmlBodyExtractor = new XmlBodyExtractor();
        var xmlBody = "<data>Some XML data</data>";
        var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(xmlBody));

        // Act
        using StreamReader reader = new StreamReader(memoryStream);
        var textSamples = await xmlBodyExtractor.ExtractBodyTextAsync(reader).ToArrayAsync();

        // Assert
        Assert.Contains("Some XML data", textSamples);
    }

    [Fact]
    public async Task ExtractBody_Chaos_ReturnsString()
    {
        // Arrange
        var rawBodyExtractor = new RawBodyExtractor();
        var rawBody = "raw data";
        var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(rawBody));

        // Act
        using StreamReader reader = new StreamReader(memoryStream);
        var textSamples = await rawBodyExtractor.ExtractBodyTextAsync(reader).ToArrayAsync();

        // Assert
        Assert.Contains("raw data", textSamples);
    }

    [Fact]
    public async Task ExtractBody_MultipleExtractorsGiven_ExtractsTextFromSupportedExtractor()
    {
        // Arrange
        var fakeExtractorOne = Substitute.For<IBodyTextExtractor>();
        var fakeExtractorTwo = Substitute.For<IBodyTextExtractor>();
        var fakeExtractorThree = Substitute.For<IBodyTextExtractor>();
        var bodyExtractor = new BodyExtractor(new[] { fakeExtractorOne, fakeExtractorTwo, fakeExtractorThree });

        var fakeHttpRequest = Substitute.For<HttpRequest>();
        fakeHttpRequest.Headers.Returns(
            new HeaderDictionary {
                { "Content-Type", "application/json" }
            });
        fakeHttpRequest.Body.Returns(
            new MemoryStream(
                Encoding.UTF8.GetBytes(
                    "{\"key\": \"value\"}")));

        fakeExtractorOne.SupportsContentType(Arg.Any<string>()).Returns(false);
        fakeExtractorTwo.SupportsContentType(Arg.Any<string>()).Returns(true);
        fakeExtractorThree.SupportsContentType(Arg.Any<string>()).Returns(false);

        // Act
        await bodyExtractor.ExtractDataAsync(fakeHttpRequest).ToArrayAsync();

        // Assert
        fakeExtractorOne.DidNotReceive().ExtractBodyTextAsync(Arg.Any<StreamReader>());
        fakeExtractorTwo.Received().ExtractBodyTextAsync(Arg.Any<StreamReader>());
        fakeExtractorThree.DidNotReceive().ExtractBodyTextAsync(Arg.Any<StreamReader>());
    }

    [Fact]
    public async Task ExtractBody_NoSupportedExtractors_DoesNotExtractTextFromBody()
    {
        // Arrange
        var fakeExtractorOne = Substitute.For<IBodyTextExtractor>();
        var fakeExtractorTwo = Substitute.For<IBodyTextExtractor>();
        var bodyExtractor = new BodyExtractor(new[] { fakeExtractorOne, fakeExtractorTwo });

        var fakeHttpRequest = Substitute.For<HttpRequest>();
        fakeHttpRequest.Headers.Returns(
            new HeaderDictionary {
                { "Content-Type", "application/json" }
            });
        fakeHttpRequest.Body.Returns(
            new MemoryStream(
                Encoding.UTF8.GetBytes(
                    "{\"key\": \"value\"}")));

        fakeExtractorOne.SupportsContentType(Arg.Any<string>()).Returns(false);
        fakeExtractorTwo.SupportsContentType(Arg.Any<string>()).Returns(false);

        // Act
        await bodyExtractor.ExtractDataAsync(fakeHttpRequest).ToArrayAsync();

        // Assert
        fakeExtractorOne.DidNotReceive().ExtractBodyTextAsync(Arg.Any<StreamReader>());
        fakeExtractorTwo.DidNotReceive().ExtractBodyTextAsync(Arg.Any<StreamReader>());
    }

    [Fact]
    public async Task ExtractHeaders_ReturnsHeadersAsStrings()
    {
        // Arrange
        var fakeRequest = Substitute.For<HttpRequest>();
        var headers = new HeaderDictionary { { "Custom-Header", "application/json" } };
        fakeRequest.Headers.Returns(headers);
        var headerExtractor = new HeadersExtractor();

        // Act
        var textSamples = await headerExtractor.ExtractDataAsync(fakeRequest).ToArrayAsync();

        // Assert
        Assert.Contains("application/json", textSamples);
    }

    [Fact]
    public async Task ExtractRoute_Segements_ReturnsSegmentsAsStrings()
    {
        // Arrange
        var fakeRequest = Substitute.For<HttpRequest>();
        var segments = new PathString("/example/foo/bar");
        fakeRequest.Path.Returns(segments);
        var routeExtractor = new RouteExtractor();

        // Act
        var textSamples = await routeExtractor.ExtractDataAsync(fakeRequest).ToArrayAsync();

        // Assert
        Assert.Contains("example", textSamples);
    }

    [Fact]
    public async Task ExtractRoute_Parameters_ReturnsParametersAsStrings()
    {
        // Arrange
        var fakeRequest = Substitute.For<HttpRequest>();
        var dictionary = new Dictionary<string, StringValues>() { { "id", new StringValues("123456789") } };
        var parameters = new QueryCollection(dictionary);
        fakeRequest.Query.Returns(parameters);
        var routeExtractor = new RouteExtractor();

        // Act
        var textSamples = await routeExtractor.ExtractDataAsync(fakeRequest).ToArrayAsync();

        // Assert
        Assert.Contains("123456789", textSamples);
    }
}
