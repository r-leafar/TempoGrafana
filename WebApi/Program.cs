using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Diagnostics;
using WebApi;

var builder = WebApplication.CreateBuilder(args);
var isDev = builder.Environment.IsDevelopment();
var configuration = builder.Configuration;

var otelUri = configuration["OTEL_EXPORTER_OTLP_ENDPOINT"]!;

Console.WriteLine($"OTEL_EXPORTER_OTLP_ENDPOINT: {otelUri}");
Console.WriteLine("Modo Dev: "+isDev);

var serviceName = "Grafana.Backend";



builder.Services.
    AddOpenTelemetry().
    ConfigureResource(resourceBuilder =>
        resourceBuilder.AddService(serviceName))
    .WithTracing(providerBuilder =>
    {
        providerBuilder
            .AddSource(serviceName)
            .SetSampler(new AlwaysOnSampler())
            .AddAspNetCoreInstrumentation()
            .AddOtlpExporter(options => {
                options.Endpoint = new Uri(otelUri);
                options.Protocol = OtlpExportProtocol.Grpc;
            });
    })
    .WithLogging(providerBuilder =>
    {
        providerBuilder.AddOtlpExporter(options => {
            options.Endpoint = new Uri(otelUri);
            options.Protocol = OtlpExportProtocol.Grpc;
        });
        
        if (isDev)
        {
            providerBuilder.AddConsoleExporter();
        } 
    });

builder.Logging.AddOpenTelemetry(options =>
{
    options.IncludeScopes = true;
    options.IncludeFormattedMessage = true;
});

var activitySource = new ActivitySource(serviceName);
builder.Services.AddSingleton(activitySource);

var app = builder.Build();

// Configure the HTTP request pipeline.

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", (ActivitySource _source, ILogger<Program> _logger) =>
{
    _logger.LogInformation("Generating weather forecast data.");

    return _source.Trace(
        name: "weatherforecastGET", 
        work: () => 
        {

            return Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast(
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
                .ToArray();
        },
       tags: (act, resultado) =>
       {
           act.SetTag("temperature.count", resultado.Length);
           act.SetTag("forecast.first_temp", resultado.FirstOrDefault()?.TemperatureC);
       });
});


app.Run();

internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
