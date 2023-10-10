using YarpPrototype.Handlers;

namespace YarpPrototype.DataExtractors;

public class HeadersExtractor : ITextExstractor
{
    public List<string>? ExtractData(HttpRequest request)
    {
        var headersTextSamples = new List<string>();

        foreach (var header in request.Headers)
        {
            if (string.IsNullOrEmpty(header.Value))
            {
                headersTextSamples.Add(header.Value);
            }
        }

        return headersTextSamples;
    }
}
