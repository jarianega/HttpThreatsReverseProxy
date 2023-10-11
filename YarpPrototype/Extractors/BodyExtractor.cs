using YarpPrototype.Handlers;

namespace YarpPrototype.DataExtractors;

public class BodyExtractor : ITextExstractor
{
    public List<string>? ExtractData(HttpRequest request)
    {
        var json = new JsonDataExtractor();
        var xml = new XmlDataExtractor();
        var raw = new RawDataExtractor();
        json.Successor = xml;
        xml.Successor = raw;

        return json.ExtractText(request);
    }
}
