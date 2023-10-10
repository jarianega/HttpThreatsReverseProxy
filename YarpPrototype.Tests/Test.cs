using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using System.Text;
using Xunit;
using System.IO;
using System.Net.Http;
using Microsoft.AspNetCore.Http;
using NSubstitute;
using System.Collections.Generic;

namespace YarpPrototype;

public class Test //: IClassFixture<CustomWebApplicationFactory<Program>>
{
    //private readonly CustomWebApplicationFactory<Program> _factory;
    //private readonly HttpClient _client;
    //private readonly MlMiddleware _mlMiddleware;

    //public Test(CustomWebApplicationFactory<Program> factory, MlMiddleware mlMiddleware)
    //{
    //    _factory = factory;
    //    _client = factory.CreateClient(new WebApplicationFactoryClientOptions
    //    {
    //        AllowAutoRedirect = false
    //    });
    //    _mlMiddleware = mlMiddleware;
    //}
    //
    //[Theory]
    //[InlineData("/")]
    //[InlineData("/Index")]
    //[InlineData("/About")]
    //[InlineData("/Privacy")]
    //[InlineData("/Contact")]
    //public async Task Get_EndpointsReturnSuccessAndCorrectContentType(string url)
    //{
    //    // Arrange
    //    var client = _factory.CreateClient();

    //    // Act
    //    var response = await client.GetAsync(url);

    //    // Assert
    //    response.EnsureSuccessStatusCode(); // Status Code 200-299
    //    Assert.Equal("text/html; charset=utf-8",
    //        response.Content.Headers.ContentType.ToString());
    //}
    //
    //[Fact]
    //public async Task Post_DeleteAllMessagesHandler_ReturnsRedirectToRoot()
    //{
    //    // Arrange
    //    var defaultPage = await _client.GetAsync("/");
    //    var content = await HtmlHelpers.GetDocumentAsync(defaultPage);

    //    //Act
    //    var response = await _client.SendAsync(
    //        (IHtmlFormElement)content.QuerySelector("form[id='messages']"),
    //        (IHtmlButtonElement)content.QuerySelector("button[id='deleteAllBtn']"));

    //    // Assert
    //    Assert.Equal(HttpStatusCode.OK, defaultPage.StatusCode);
    //    Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    //    Assert.Equal("/", response.Headers.Location.OriginalString);
    //}


    //private readonly TestServer _server;
    //private readonly HttpClient _client;

    //public Test()
    //{
    //    _server = new TestServer(new WebHostBuilder()
    //        .UseStartup<Program>()
    //    );
    //    _client = _server.CreateClient();
    //}

    //[Fact]
    //public void ExtractText_WithJsonContentType_ReturnsJsonBody()
    //{
    //    //// Arrange: Create an HTTP request with the desired content type and body
    //    //var request = new HttpRequestMessage(HttpMethod.Post, "/your-endpoint-url");
    //    //request.Headers.Add("Content-Type", "application/json");
    //    //var jsonBody = "{\"key\": \"value\"}";
    //    //request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

    //    //// Act: Send the request to the TestServer
    //    //var response = await _client.SendAsync(request);

    //    //// Assert: Check the response
    //    //Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
    //    //// Add more assertions as needed
    //    //var responseBody = await response.Content.ReadAsStringAsync();
    //    //var middleware = new MlMiddleware(null); // Pass null for the RequestDelegate since it's not used here
    //    //var textSamples = middleware.ExtractText(request);

    //    //// Verify that ExtractText() extracts the JSON body correctly
    //    //Assert.Contains(jsonBody, textSamples);

    //    // Arrange: Create a mock of HttpRequest
    //    var fakeRequest = Substitute.For<HttpRequest>();
    //    var headers = new HeaderDictionary { { "Content-Type", "application/json" } };
    //    fakeRequest.Headers.Returns(headers);

    //    var jsonBody = "{\"key\": \"value\"}";
    //    var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(jsonBody));
    //    fakeRequest.Body.Returns(memoryStream);

    //    // Create an instance of MlMiddleware
    //    var middleware = new MlMiddleware(null); // Pass null for the RequestDelegate since it's not used here

    //    // Act: Call the ExtractText() method with the mock request
    //    var textSamples = middleware.ExtractText(fakeRequest);

    //    // Assert: Verify that ExtractText() extracts the JSON body correctly
    //    Assert.Contains(jsonBody, textSamples);
    //}

    //[Fact]
    //public void ExtractText_WithXmlContentType_ReturnsXmlBody()
    //{
    //    // Arrange: Create a mock of HttpRequest
    //    var fakeRequest = Substitute.For<HttpRequest>();
    //    var headers = new HeaderDictionary { { "Content-Type", "application/xml" } };
    //    fakeRequest.Headers.Returns(headers);

    //    var xmlBody = "<data>Some XML data</data>";
    //    var memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(xmlBody));
    //    fakeRequest.Body.Returns(memoryStream);

    //    // Create an instance of MlMiddleware
    //    var middleware = new MlMiddleware(null); // Pass null for the RequestDelegate since it's not used here

    //    // Act: Call the ExtractText() method with the mock request
    //    var textSamples = middleware.ExtractText(fakeRequest);

    //    // Assert: Verify that ExtractText() extracts the JSON body correctly
    //    Assert.Contains("Some XML data", textSamples);
    //}


    [Fact]
    public void MlMiddleware_RequestInputJson_ExtractsDataCorrect()
    {
        // Arrange
        //var request = new HttpRequestMessage(HttpMethod.Post, _client.BaseAddress);
        //request.Headers.Add("Content-Type", "application/json");
        //var data = "";
        //request.Content = new StringContent(data);

        //_client.Send(request);

        // Act
        //var textSample = _mlMiddleware.ExtractText();

        // Assert
        //Assert.Contains(data, textSample);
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

    public class CustomWebApplicationFactory<TProgram>
        : WebApplicationFactory<TProgram> where TProgram : class
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
        }
    }
}
