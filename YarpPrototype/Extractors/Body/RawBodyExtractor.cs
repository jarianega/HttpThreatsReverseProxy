namespace YarpPrototype.Extractors.Body;

public class RawBodyExtractor : IBodyTextExtractor
{
    public bool SupportsContentType(string contentType)
    {
        return true;
    }

    public async Task<string[]> ExtractBodyTextAsync(StreamReader reader)
    {
        return new[] { await reader.ReadToEndAsync() };
    }
}
