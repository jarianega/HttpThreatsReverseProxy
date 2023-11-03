using YarpPrototype.Extractors.Request;

namespace YarpPrototype;

public class ThreatPreventionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IEnumerable<IRequestTextExtractor> _textExtractors;

    public ThreatPreventionMiddleware(
        RequestDelegate next,
        IEnumerable<IRequestTextExtractor> textExtractors)
    {
        _next = next;
        _textExtractors = textExtractors;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var textSamplesTasks = _textExtractors.Select(x => x.ExtractDataAsync(context.Request));
        var textSamples = await Task.WhenAll(textSamplesTasks);
        var textSamplesFlattened = textSamples.SelectMany(x => x);

        var maliciousInput = textSamplesFlattened.FirstOrDefault(HasMaliciousInput);

        if (maliciousInput != null)
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        await _next(context);
    }

    private static bool HasMaliciousInput(string textSample)
    {
        if(string.IsNullOrWhiteSpace(textSample)) return false;

        var sampleData = new MLModel.ModelInput()
        {
            Payload = textSample,
            Length = textSample.Length.ToString()
        };

        lock (typeof(MLModel))
        {
            var result = MLModel.Predict(sampleData);
            return result.PredictedLabel == "anom";
        }
    }
}
public static class ThreatPreventionMiddlewareExtensions
{
    public static IApplicationBuilder UseThreatPrevention(
        this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ThreatPreventionMiddleware>();
    }
}