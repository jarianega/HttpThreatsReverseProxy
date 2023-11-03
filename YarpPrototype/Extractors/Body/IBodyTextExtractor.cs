namespace YarpPrototype.Extractors.Body;

public interface IBodyTextExtractor
{
    bool SupportsContentType(string contentType);
    Task<string[]> ExtractBodyTextAsync(StreamReader requestBodyReader);
}
