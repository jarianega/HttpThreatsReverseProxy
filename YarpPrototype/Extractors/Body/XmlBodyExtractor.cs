using System.Xml.Serialization;

namespace YarpPrototype.Extractors.Body;

public class XmlBodyExtractor : IBodyTextExtractor
{
    public bool SupportsContentType(string contentType)
    {
        return contentType == "application/xml";
    }

    public async Task<string[]> ExtractBodyTextAsync(StreamReader reader)
    {
        XmlSerializer serializer = new XmlSerializer(typeof(string));
        return (string[])(new[] { serializer.Deserialize(reader) });
    }
}
