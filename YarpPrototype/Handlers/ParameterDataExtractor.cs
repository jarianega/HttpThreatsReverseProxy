using YarpPrototype.DataExtractors;

namespace YarpPrototype.Handlers;

public class ParameterDataExtractor : DataExtractor
{
    public override List<string>? ExtractText(HttpRequest request)
    {
        var urlParametersTextSamples = new List<string>();

        foreach (var parameter in request.Query)
        {
            if (string.IsNullOrEmpty(parameter.Value))
            {
                urlParametersTextSamples.Add(parameter.Value);
            }
        }

        var sucessor = Successor.ExtractText(request);

        if (sucessor != null)
        {
            urlParametersTextSamples.AddRange(sucessor);
        }

        return urlParametersTextSamples;
    }
}
