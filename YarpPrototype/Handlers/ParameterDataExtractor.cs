using YarpPrototype.DataExtractors;

namespace YarpPrototype.Handlers;

public class ParameterDataExtractor : Handler
{
    public List<string>? ExtractData(HttpRequest request)
    {
        var urlParametersTextSamples = new List<string>();

        foreach (var parameter in request.Query)
        {
            if (string.IsNullOrEmpty(parameter.Value))
            {
                urlParametersTextSamples.Add(parameter.Value);
            }
        }

        return urlParametersTextSamples;
    }
}
