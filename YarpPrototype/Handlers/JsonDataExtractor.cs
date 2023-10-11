namespace YarpPrototype.Handlers;

public class JsonDataExtractor : DataExtractor
{
    public override List<string>? ExtractText(HttpRequest request)
    {
        if(request.Body == null)
        {
            return null;
        }

        if(request.Headers.ContentType == "application/json")
        {
            using (StreamReader reader = new StreamReader(request.Body))
            {
                return new List<string>() { reader.ReadToEnd() };
            }
        }
        else if (Successor != null)
        {
            return Successor.ExtractText(request);
        }
        else
        {
            return null;
        }
    }
}
