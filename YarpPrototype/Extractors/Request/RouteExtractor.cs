namespace YarpPrototype.Extractors.Request;

public class RouteExtractor : IRequestTextExtractor
{
    public async IAsyncEnumerable<string> ExtractDataAsync(HttpRequest request)
    {
        var routeTextSamples = request.Path
            .ToString()
            .Split('/')
            .ToAsyncEnumerable();

        await foreach ( var routeTextSample in routeTextSamples)
        {
            yield return routeTextSample;
        }

        var urlParametersTextSamples = request.Query
            .Select(x => x.Value.ToString())
            .Where(x => !string.IsNullOrEmpty(x));

        foreach ( var urlParameter in urlParametersTextSamples)
        {
            yield return urlParameter;
        }
    }
}
