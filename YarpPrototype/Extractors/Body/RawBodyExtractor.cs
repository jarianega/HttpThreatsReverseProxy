namespace YarpPrototype.Extractors.Body;

public class RawBodyExtractor : IBodyTextExtractor
{
    public bool SupportsContentType(string contentType)
    {
        return true;
    }

    public async IAsyncEnumerable<string> ExtractBodyTextAsync(Stream stream)
    {
        using var reader = new StreamReader(stream);
        yield return await reader.ReadToEndAsync();
    }
}
