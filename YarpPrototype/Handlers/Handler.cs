namespace YarpPrototype.Handlers;

public abstract class Handler
{
    public Handler Successor { get; set; }

    public abstract void ExtractText(HttpRequest request);
}
