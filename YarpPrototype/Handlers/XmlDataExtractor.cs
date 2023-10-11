using System.Xml.Serialization;

namespace YarpPrototype.Handlers;

public class XmlDataExtractor : DataExtractor
{
    public override List<string>? ExtractText(HttpRequest request)
    {
        if (request.Headers.ContentType == "application/xml")
        {
            XmlSerializer serializer = new XmlSerializer(typeof(string));
            return serializer.Deserialize(request.Body) as List<string>;
        }
        else if (Successor != null)
        {
            return Successor.ExtractText(request);
        }
        else
        {
            return null;
        }
    }
}
