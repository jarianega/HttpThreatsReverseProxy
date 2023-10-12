namespace YarpPrototype.Extractors.Request;

public class HeadersExtractor : IRequestTextExtractor
{
    public string[] ExtractData(HttpRequest request)
    {
        return request.Headers
            .Select(x => x.Value.ToString())
            .Where(x => !string.IsNullOrEmpty(x))
            .ToArray();
    }
}
