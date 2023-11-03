using YarpPrototype.Extractors.Body;

namespace YarpPrototype.Extractors.Request;

public class BodyExtractor : IRequestTextExtractor
{
    private readonly IEnumerable<IBodyTextExtractor> _bodyTextExtractors;

    public BodyExtractor(IEnumerable<IBodyTextExtractor> bodyTextExtractors) {
        _bodyTextExtractors = bodyTextExtractors;
    }

    public async Task<string[]> ExtractDataAsync(HttpRequest request)
    {
        using var reader = new StreamReader(request.Body);
        return await _bodyTextExtractors
            .Where(x => x.SupportsContentType(request.Headers.ContentType))
            .Select(x => x.ExtractBodyTextAsync(reader))
            .SingleOrDefault(Task.FromResult(Array.Empty<string>()));
    }
}
