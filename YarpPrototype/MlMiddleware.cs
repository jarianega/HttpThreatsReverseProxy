using System.Xml.Serialization;
using YarpPrototype.Handlers;

namespace YarpPrototype;

public class MlMiddleware
{
    private readonly RequestDelegate _next;
    private readonly Handler _handler;

    public MlMiddleware(
        RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var textSamples = ExtractText(context.Request);

        foreach (var textSample in textSamples)
        {
            var sampleData = new MLModel.ModelInput()
            {
                Payload = textSample,
                Length = textSample.Length.ToString()
            };

            // Load model and predict output of sample data
            var result = MLModel.Predict(sampleData);

            // If Prediction is 1, sentiment is "Positive"; otherwise, sentiment is "Negative"
            if (result.PredictedLabel != "norm")
            {
                return;
            }
        }

        // Call the next delegate/middleware in the pipeline.
        await _next(context);
    }

    public void SetUpChainOfResponsibility()
    {
        Handler headerHandler = new HeadersExtractor();
        Handler routeHandler = new RouteExtractor();
        Handler bodyHandler = new BodyExtractor();
        headerHandler.Successor = routeHandler;
        routeHandler.Successor = bodyHandler;
    }

    public List<string> ExtractText(HttpRequest request) //public because of testing
    {
        var textSamples = new List<string>();

        var headers = request.Headers;
        var headersTextSample = ExtractHeaders(headers);
        if (headersTextSample != null && headersTextSample.Count > 0)
        {
            textSamples.AddRange(headersTextSample);
        }

        var body = request.Body;
        string? bodyTextSample;
        if (headers.ContentType == "application/json")
        {
            using (StreamReader reader = new StreamReader(body))
            {
                bodyTextSample = reader.ReadToEnd();
            }
        }
        else if (headers.ContentType == "application/xml")
        {
            bodyTextSample = ExtractBodyFromXml(body);
        }
        else
        {
            bodyTextSample = ExtractBodyFromRawAsync(body);
        }
        if (!string.IsNullOrEmpty(bodyTextSample))
        {
            textSamples.Add(bodyTextSample);
        }

        var urlParameters = request.Query;
        var urlParametersTextSample = ExtractUrlParameters(urlParameters);
        if (urlParametersTextSample != null && urlParametersTextSample.Count > 0)
        {
            textSamples.AddRange(urlParametersTextSample);
        }

        var urlRouteSegments = request.Path.ToString().Split("/");
        if (urlRouteSegments != null && urlRouteSegments.Length > 0)
        {
            textSamples.AddRange(urlRouteSegments);
        }

        return textSamples;
    }

    private List<string> ExtractHeaders(IHeaderDictionary headers)
    {
        var headersTextSamples = new List<string>();

        foreach (var header in headers)
        {
            if (string.IsNullOrEmpty(header.Value))
            {
                headersTextSamples.Add(header.Value);
            }
        }

        return headersTextSamples;
    }

    private string? ExtractBodyFromXml(Stream body)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(string));
        return serializer.Deserialize(body) as string;
    }

    private string ExtractBodyFromRawAsync(Stream body)
    {
        var bodyStream = new StreamReader(body);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        return bodyStream.ReadToEnd();
    }

    private List<string> ExtractUrlParameters(IQueryCollection urlParameters)
    {
        var urlParametersTextSamples = new List<string>();

        foreach (var parameter in urlParameters)
        {
            if (string.IsNullOrEmpty(parameter.Value))
            {
                urlParametersTextSamples.Add(parameter.Value);
            }
        }

        return urlParametersTextSamples;
    }
}
public static class MlMiddlewareExtensions
{
    public static IApplicationBuilder UseMlMiddleware(
        this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<MlMiddleware>();
    }
}