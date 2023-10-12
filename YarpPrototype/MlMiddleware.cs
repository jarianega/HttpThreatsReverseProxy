using YarpPrototype.Extractors.Request;

namespace YarpPrototype;

public class MlMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IEnumerable<IRequestTextExtractor> _textExtractors;

    public MlMiddleware(
        RequestDelegate next,
        IEnumerable<IRequestTextExtractor> textExtractors)
    {
        _next = next;
        _textExtractors = textExtractors;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var textSamples = _textExtractors.SelectMany(x => x.ExtractData(context.Request));

        if (textSamples.Any(HasMaliciousInput))
        {
            return;
        }

        await _next(context);
    }

    private static bool HasMaliciousInput(string textSample)
    {
        var sampleData = new MLModel.ModelInput()
        {
            Payload = textSample,
            Length = textSample.Length.ToString()
        };

        var result = MLModel.Predict(sampleData);
        return result.PredictedLabel == "anom";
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