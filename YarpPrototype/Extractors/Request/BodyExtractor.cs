using YarpPrototype.Extractors.Body;

namespace YarpPrototype.Extractors.Request;

public class BodyExtractor : IRequestTextExtractor
{
    private readonly IEnumerable<IBodyTextExtractor> _bodyTextExtractors;

    public BodyExtractor(IEnumerable<IBodyTextExtractor> bodyTextExtractors) {
        _bodyTextExtractors = bodyTextExtractors;
    }

    public string[] ExtractData(HttpRequest request)
    {
        using var reader = new StreamReader(request.Body);
        return _bodyTextExtractors
            .Where(x => x.SupportsContentType(request.Headers.ContentType))
            .Select(x => x.ExtractBodyText(reader))
            .SingleOrDefault(Array.Empty<string>());
    }
}
