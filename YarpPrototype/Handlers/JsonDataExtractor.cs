using YarpPrototype.DataExtractors;

namespace YarpPrototype.Handlers;

public class JsonDataExtractor : Handler
{
    public List<string>? ExtractData(HttpRequest request)
    {
        using (StreamReader reader = new StreamReader(request.Body))
        {
            return new List<string>() { reader.ReadToEnd() };
        }
    }

    public override void ExtractText(HttpRequest request)
    {
        if(request.Headers.ContentType == "application/json")
        {
            using (StreamReader reader = new StreamReader(request.Body))
            {
                return new List<string>() { reader.ReadToEnd() };
            }
        }
        else if (Successor != null)
        {
            Successor.ExtractText(request);
        }
    }
}
