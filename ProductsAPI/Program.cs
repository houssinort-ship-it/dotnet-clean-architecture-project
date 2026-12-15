using ApplicationLayer;
using InfrastructureLayer;
using InfrastructureLayer.Data;
using ProductsAPI.Middleware;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// --- Services -------------------------------------------------------------
builder.Services.AddControllers();

// OpenAPI document + interactive Scalar UI (development only, see below).
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// One composition root per layer keeps Program.cs small and the layers in charge
// of their own registrations.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddHealthChecks();

var app = builder.Build();

// --- HTTP pipeline -------------------------------------------------------
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options => options
        .WithTitle("Products API")
        .WithTheme(ScalarTheme.BluePlanet)
        .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient));

    // Convenience for local runs: the demo database is created and migrated on start.
    if (app.Configuration.GetValue("Database:MigrateOnStartup", defaultValue: true))
    {
        await app.Services.ApplyMigrationsAsync();
    }
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();
