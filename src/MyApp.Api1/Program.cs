using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddHttpClient("Api2", client =>
{
    client.BaseAddress = new Uri("http://localhost:5213");
});

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("MyApp.Api1"))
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

app.MapGet("/weatherforecast", async (IHttpClientFactory httpClientFactory) =>
{
    var client = httpClientFactory.CreateClient("Api2");
    var weatherSummary = await client.GetFromJsonAsync<WeatherSummary>("/weather-summary");

    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            weatherSummary?.TemperatureC ?? Random.Shared.Next(-20, 55),
            weatherSummary?.Summary ?? "Unknown"
        ))
        .ToArray();

    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherSummary(string Summary, int TemperatureC);

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
