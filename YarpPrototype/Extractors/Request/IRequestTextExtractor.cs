namespace YarpPrototype.Extractors.Request;

public interface IRequestTextExtractor
{
    public IAsyncEnumerable<string> ExtractDataAsync(HttpRequest request);
}
