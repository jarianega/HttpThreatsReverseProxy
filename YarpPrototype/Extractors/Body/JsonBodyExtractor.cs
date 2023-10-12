namespace YarpPrototype.Extractors.Body;

public class JsonBodyExtractor : IBodyTextExtractor
{
    public bool SupportsContentType(string contentType)
    {
        return contentType == "application/json";
    }

    public string[] ExtractText(StreamReader reader)
    {
        return new[] { reader.ReadToEnd() };
    }
}
