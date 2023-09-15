using System.Globalization;
using YarpPrototype;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

//custom middleware for ML
app.Use(async (context, next) =>
{
    var sampleData = new SentimentModel.ModelInput()
    {
        Col0 = "This restaurant is not good"
    };

    // Load model and predict output of sample data
    var result = SentimentModel.Predict(sampleData);

    // If Prediction is 1, sentiment is "Positive"; otherwise, sentiment is "Negative"
    if(result.PredictedLabel == 1)
    {
        // Call the next delegate/middleware in the pipeline.
        await next(context);
    }    
});

app.MapReverseProxy();
//app.MapGet("/", () => "Hello World!");

app.Run();
