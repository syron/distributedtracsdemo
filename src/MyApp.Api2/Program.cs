using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("MyApp.Api2"))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddConsoleExporter());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weather-summary", () =>
{
    var summary = summaries[Random.Shared.Next(summaries.Length)];
    var temperatureC = Random.Shared.Next(-20, 55);

    return new WeatherSummary(summary, temperatureC);
})
.WithName("GetWeatherSummary");

app.Run();

record WeatherSummary(string Summary, int TemperatureC);
