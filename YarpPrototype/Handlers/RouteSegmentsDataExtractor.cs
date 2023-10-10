using YarpPrototype.DataExtractors;

namespace YarpPrototype.Handlers;

public class RouteSegmentsDataExtractor : Handler
{
    public List<string> ExtractData(HttpRequest request)
    {
        return request.Path.ToString().Split("/").ToList();
    }
}
