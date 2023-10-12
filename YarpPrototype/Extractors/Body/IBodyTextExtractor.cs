namespace YarpPrototype.Extractors.Body;

public interface IBodyTextExtractor
{
    bool SupportsContentType(string contentType);
    string[] ExtractText(StreamReader requestBodyReader);
}
