namespace YarpPrototype.DataExtractors;

public interface ITextExstractor
{
    public List<string>? ExtractData(HttpRequest request);
}
