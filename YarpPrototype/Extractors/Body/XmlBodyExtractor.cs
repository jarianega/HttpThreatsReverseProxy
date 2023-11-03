using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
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
        var xmlElement = XElement.Load(reader);

        return ExtractValuesFromXmlElement(xmlElement);
    }

    private static string[] ExtractValuesFromXmlElement(XElement xmlElement)
    {
        if (!xmlElement.HasElements)
        {
            return new string[] { xmlElement.Value.Trim() };
        }

        var values = new List<string>();

        var enumerator = xmlElement.Elements();
        foreach (var element in enumerator)
        {
            values.Add(element.Name.LocalName);
            values.AddRange(ExtractValuesFromXmlElement(element));
        }

        var attributes = xmlElement.Attributes();
        foreach (var attribute in attributes)
        {
            values.Add(attribute.Name.LocalName);
            values.Add(attribute.Value.Trim());
        }

        return values.ToArray();
    }
}
