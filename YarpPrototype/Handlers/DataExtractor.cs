namespace YarpPrototype.Handlers;

public abstract class DataExtractor
{
    public DataExtractor Successor { get; set; }

    public abstract List<string>? ExtractText(HttpRequest request);
}
