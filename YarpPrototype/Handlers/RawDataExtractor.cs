using YarpPrototype.DataExtractors;

namespace YarpPrototype.Handlers;

public class RawDataExtractor : Handler
{
    public List<string>? ExtractData(HttpRequest request)
    {
        var bodyStream = new StreamReader(request.Body);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        return new List<string>() { bodyStream.ReadToEnd() };
    }
}
