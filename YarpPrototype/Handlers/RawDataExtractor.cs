namespace YarpPrototype.Handlers;

public class RawDataExtractor : DataExtractor
{
    public override List<string>? ExtractText(HttpRequest request)
    {
        var bodyStream = new StreamReader(request.Body);
        bodyStream.BaseStream.Seek(0, SeekOrigin.Begin);
        return new List<string>() { bodyStream.ReadToEnd() };
    }
}
