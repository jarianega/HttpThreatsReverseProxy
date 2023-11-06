using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption;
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

    public async IAsyncEnumerable<string> ExtractBodyTextAsync(StreamReader reader)
    {
        var xmlElement = XElement.Load(reader);
        var valuesFromElement = ExtractValuesFromXmlElement(xmlElement);
        foreach ( var value in valuesFromElement )
        {
            yield return value;
        }
    }

    private static IEnumerable<string> ExtractValuesFromXmlElement(XElement xmlElement)
    {
        if (!xmlElement.HasElements)
        {
            yield return xmlElement.Value.Trim();
            yield break;
        }

        var enumerator = xmlElement.Elements();
        foreach (var element in enumerator)
        {
            yield return element.Name.LocalName;
            var values = ExtractValuesFromXmlElement(element);
            foreach (var value in values)
            {
                yield return value.Trim();
            }
        }

        var attributes = xmlElement.Attributes();
        foreach (var attribute in attributes)
        {
            yield return attribute.Name.LocalName;
            yield return attribute.Value.Trim();
        }
    }
}
