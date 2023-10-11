using YarpPrototype.DataExtractors;

namespace YarpPrototype.Handlers;

public class RouteSegmentsDataExtractor : DataExtractor
{
    public override List<string>? ExtractText(HttpRequest request)
    {
        return request.Path.ToString().Split("/").ToList();
    }
}
