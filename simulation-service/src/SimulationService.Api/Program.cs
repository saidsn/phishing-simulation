using SimulationService.Api.Pages;
using SimulationService.Application;
using SimulationService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Compose the layers: application use cases + their infrastructure adapters.
// Each layer owns the configuration it needs (bound from appsettings + env vars).
builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddSingleton<AwarenessPageProvider>();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

// Lightweight health check, handy for Docker and manual smoke tests.
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
