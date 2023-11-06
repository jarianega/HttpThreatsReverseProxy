using YarpPrototype.Extractors.Body;

namespace YarpPrototype.Extractors.Request;

public class BodyExtractor : IRequestTextExtractor
{
    private readonly IEnumerable<IBodyTextExtractor> _bodyTextExtractors;

    public BodyExtractor(IEnumerable<IBodyTextExtractor> bodyTextExtractors)
    {
        _bodyTextExtractors = bodyTextExtractors;
    }

    public async IAsyncEnumerable<string> ExtractDataAsync(HttpRequest request)
    {
        using var reader = new StreamReader(request.Body);

        var bodyArgumentsEnumerable = _bodyTextExtractors
            .Where(x => x.SupportsContentType(request.Headers.ContentType))
            .Select(x => x.ExtractBodyTextAsync(reader))
            .FirstOrDefault();

        if (bodyArgumentsEnumerable == null)
        {
            yield break;
        }

        await foreach (var argument in bodyArgumentsEnumerable)
        {
            yield return argument;
        }
    }
}
