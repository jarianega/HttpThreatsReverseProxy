using System.Text;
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
        if (request.Method == "GET")
        {
            yield break;
        }

        request.EnableBuffering();

        try
        {
            var bodyArgumentsEnumerable = _bodyTextExtractors
                .Where(x => x.SupportsContentType(request.Headers.ContentType))
                .Select(x => x.ExtractBodyTextAsync(request.Body))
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
        finally
        {
            if(request.Body.CanSeek)
            {
                request.Body.Position = 0;
            }
        }
    }
}
