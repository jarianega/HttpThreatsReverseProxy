using System.Text.RegularExpressions;

namespace YarpPrototype.Extractors.Request;

public class HeadersExtractor : IRequestTextExtractor
{
    public async IAsyncEnumerable<string> ExtractDataAsync(HttpRequest request)
    {
        var whiteListedHeaders = new []{ "accept", "accept-encoding", "accept-language", "content-length", "content-type", "user-agent", ":path", "sec-fetch-dest" };

        var headers = request.Headers
            .Where(x => !whiteListedHeaders.Contains(x.Key.ToLower()))
            .Select(x => x.Value.ToString())
            .Where(x => !string.IsNullOrEmpty(x));

        foreach (var header in headers)
        {
            yield return header;
        }
    }
}