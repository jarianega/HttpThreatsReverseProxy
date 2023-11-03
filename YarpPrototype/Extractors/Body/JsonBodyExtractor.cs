namespace YarpPrototype.Extractors.Body;

public class JsonBodyExtractor : IBodyTextExtractor
{
    public bool SupportsContentType(string contentType)
    {
        return contentType == "application/json";
    }

    public async Task<string[]> ExtractBodyTextAsync(StreamReader reader)
    {
        return new[] { await reader.ReadToEndAsync() };
    }
}
 