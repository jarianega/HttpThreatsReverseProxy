namespace YarpPrototype.Extractors.Request;

public interface IRequestTextExtractor
{
    public string[] ExtractData(HttpRequest request);
}
