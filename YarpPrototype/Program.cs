using YarpPrototype;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

//custom middleware for ML
app.UseMlMiddleware();

app.MapReverseProxy();

app.Run();

public partial class Program { }