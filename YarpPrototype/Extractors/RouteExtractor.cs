using YarpPrototype.Handlers;

namespace YarpPrototype.DataExtractors;

public class RouteExtractor : ITextExstractor
{
    public List<string>? ExtractData(HttpRequest request)
    {
        var routeParameters = new ParameterDataExtractor(); 
        var routeSegments = new RouteSegmentsDataExtractor();
        routeParameters.Successor = routeSegments;

        return routeParameters.ExtractText(request);
    }
}
