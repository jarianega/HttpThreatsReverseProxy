namespace YarpPrototype.Extractors.Body;

public class RawBodyExtractor : IBodyTextExtractor
{
    public bool SupportsContentType(string contentType)
    {
        return true;
    }

    public string[] ExtractText(StreamReader reader)
    {
        return new[] { reader.ReadToEnd() };
    }
}
