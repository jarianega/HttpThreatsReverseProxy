using YarpPrototype.Extractors.Body;
using YarpPrototype.Extractors.Request;
using YarpPrototype.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

builder.Services.AddSingleton<IRequestTextExtractor, RouteExtractor>();
builder.Services.AddSingleton<IRequestTextExtractor, HeadersExtractor>();
builder.Services.AddSingleton<IRequestTextExtractor, BodyExtractor>();

builder.Services.AddSingleton<IBodyTextExtractor, JsonBodyExtractor>();
builder.Services.AddSingleton<IBodyTextExtractor, XmlBodyExtractor>();
builder.Services.AddSingleton<IBodyTextExtractor, RawBodyExtractor>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigin",
        builder => builder.WithOrigins("http://45.136.70.5:9090/"));
    });

var app = builder.Build();

app.UseCors("AllowSpecificOrigin");

//custom middleware for ML
app.UseThreatPrevention();

//custom middleware for creating cryptographic signature
app.UseSignature();

app.MapReverseProxy();

app.Run();

public partial class Program { }