using YarpPrototype;
using YarpPrototype.Extractors.Body;
using YarpPrototype.Extractors.Request;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddScoped<IRequestTextExtractor, RouteExtractor>();
builder.Services.AddScoped<IRequestTextExtractor, HeadersExtractor>();
builder.Services.AddScoped<IRequestTextExtractor, BodyExtractor>();

builder.Services.AddScoped<IBodyTextExtractor, JsonBodyExtractor>();
builder.Services.AddScoped<IBodyTextExtractor, XmlBodyExtractor>();
builder.Services.AddScoped<IBodyTextExtractor, RawBodyExtractor>();

var app = builder.Build();

//custom middleware for ML
app.UseMlMiddleware();

//custom middleware for creating cryptographic signature
app.UseSignatureMiddleware();

app.MapReverseProxy();

app.Run();

public partial class Program { }