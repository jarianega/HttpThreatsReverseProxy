using Microsoft.ML.Transforms;
using System.Reflection.PortableExecutable;
using System.Text.Json;

namespace YarpPrototype.Extractors.Body;

public class JsonBodyExtractor : IBodyTextExtractor
{
    public bool SupportsContentType(string contentType)
    {
        return contentType == "application/json";
    }

    public async IAsyncEnumerable<string> ExtractBodyTextAsync(Stream stream)
    {
        var jsonElement = await JsonDocument.ParseAsync(stream);
        var valuesFromElement = ExtractValuesFromJsonElement(jsonElement.RootElement);
        foreach( var value in valuesFromElement )
        {
            yield return value;
        }
    }

    private static IEnumerable<string> ExtractValuesFromJsonElement(JsonElement jsonElement)
    {
        if(jsonElement.ValueKind == JsonValueKind.String)
        {
            yield return jsonElement.GetString() ?? String.Empty;
            yield break;
        }

        if (jsonElement.ValueKind == JsonValueKind.Object)
        {
            var enumerator = jsonElement.EnumerateObject();
            foreach (var property in enumerator)
            {
                yield return property.Name;
                var values = ExtractValuesFromJsonElement(property.Value);
                foreach(var value in values)
                {
                    yield return value;
                }
            }
        }
        else if (jsonElement.ValueKind == JsonValueKind.Array)
        {
            var enumerator = jsonElement.EnumerateArray();
            foreach (var element in enumerator)
            {
                var values = ExtractValuesFromJsonElement(element);
                foreach (var value in values)
                {
                    yield return value;
                }
            }
        }
    }
}
