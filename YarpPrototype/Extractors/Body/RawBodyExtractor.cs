namespace YarpPrototype.Extractors.Body;

public class RawBodyExtractor : IBodyTextExtractor
{
    public bool SupportsContentType(string contentType)
    {
        return true;
    }

    public async IAsyncEnumerable<string> ExtractBodyTextAsync(StreamReader reader)
    {
        yield return await reader.ReadToEndAsync();
    }
}
