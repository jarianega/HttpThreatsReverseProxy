using Microsoft.ML.Transforms;
using System.Text.Json;

namespace YarpPrototype.Extractors.Body;

public class JsonBodyExtractor : IBodyTextExtractor
{
    public bool SupportsContentType(string contentType)
    {
        return contentType == "application/json";
    }

    public async Task<string[]> ExtractBodyTextAsync(StreamReader reader)
    {
        var jsonElement = JsonDocument.Parse(reader.BaseStream).RootElement;

        return ExtractValuesFromJsonElement(jsonElement);
    }

    private static string[] ExtractValuesFromJsonElement(JsonElement jsonElement)
    {
        if(jsonElement.ValueKind == JsonValueKind.String)
        {
            return new string[]{ jsonElement.GetString()! };
        }

        var values = new List<string>();

        if (jsonElement.ValueKind == JsonValueKind.Object)
        {
            var enumerator = jsonElement.EnumerateObject();
            foreach (var property in enumerator)
            {
                values.Add(property.Name);
                values.AddRange(ExtractValuesFromJsonElement(property.Value));
            }
        }
        else if (jsonElement.ValueKind == JsonValueKind.Array)
        {
            var enumerator = jsonElement.EnumerateArray();
            foreach (var element in enumerator)
            {
                values.AddRange(ExtractValuesFromJsonElement(element));
            }
        }

        return values.ToArray();
    }
}
