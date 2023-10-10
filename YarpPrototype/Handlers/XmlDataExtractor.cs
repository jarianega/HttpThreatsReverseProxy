using System.Xml.Serialization;
using YarpPrototype.DataExtractors;

namespace YarpPrototype.Handlers;

public class XmlDataExtractor : Handler
{
    public List<string>? ExtractData(HttpRequest request)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(string));
        return serializer.Deserialize(request.Body) as List<string>;
    }
}
