using BatteryHealthAnalyzer.Application.Service_Implementation;
using BatteryHealthAnalyzer.Domain;
using BatteryHealthAnalyzer.Domain.Interface;
using BatteryHealthAnalyzer.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// DI
builder.Services.AddSingleton<IBatteryAnalyzer, BatteryAnalyzerService>();
builder.Services.AddSingleton<InMemoryBatteryStore>();

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enable Swagger middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Endpoint
app.MapPost("/analyze-battery", (BatteryReading reading, IBatteryAnalyzer analyzer, InMemoryBatteryStore store) =>
{
    store.Add(reading);
    var result = analyzer.Analyze(reading);
    return Results.Ok(result);
});

app.Run();
