namespace YarpPrototype.Extractors.Request;

public interface IRequestTextExtractor
{
    public Task<string[]> ExtractDataAsync(HttpRequest request);
}
