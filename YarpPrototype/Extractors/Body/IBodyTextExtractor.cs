namespace YarpPrototype.Extractors.Body;

public interface IBodyTextExtractor
{
    bool SupportsContentType(string contentType);
    string[] ExtractBodyText(StreamReader requestBodyReader);
}
