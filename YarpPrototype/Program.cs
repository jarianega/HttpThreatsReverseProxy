using YarpPrototype;
using YarpPrototype.Extractors.Body;
using YarpPrototype.Extractors.Request;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddSingleton<IRequestTextExtractor, RouteExtractor>();
builder.Services.AddSingleton<IRequestTextExtractor, HeadersExtractor>();
builder.Services.AddSingleton<IRequestTextExtractor, BodyExtractor>();

builder.Services.AddSingleton<IBodyTextExtractor, JsonBodyExtractor>();
builder.Services.AddSingleton<IBodyTextExtractor, XmlBodyExtractor>();
builder.Services.AddSingleton<IBodyTextExtractor, RawBodyExtractor>();

var app = builder.Build();

//custom middleware for ML
app.UseThreatPrevention();

//custom middleware for creating cryptographic signature
app.UseSignature();

app.MapReverseProxy();

app.Run();

public partial class Program { }