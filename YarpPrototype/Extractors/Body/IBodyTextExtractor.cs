namespace YarpPrototype.Extractors.Body;

public interface IBodyTextExtractor
{
    bool SupportsContentType(string contentType);
    IAsyncEnumerable<string> ExtractBodyTextAsync(StreamReader requestBodyReader);
}
