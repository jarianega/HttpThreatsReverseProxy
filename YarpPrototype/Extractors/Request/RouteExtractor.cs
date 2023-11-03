namespace YarpPrototype.Extractors.Request;

public class RouteExtractor : IRequestTextExtractor
{
    public async Task<string[]> ExtractDataAsync(HttpRequest request)
    {
        var routeTextSamples = request.Path
            .ToString()
            .Split('/');

        var urlParametersTextSamples = request.Query
            .Select(x => x.Value.ToString())
            .Where(x => !string.IsNullOrEmpty(x))
            .ToArray();

        return routeTextSamples.Union(urlParametersTextSamples).ToArray();
    }
}
