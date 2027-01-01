using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using SliceStarter.Api.Features.Tasks;
using SliceStarter.Api.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks().AddCheck<DatabaseHealthCheck>("database");
var connection = builder.Configuration.GetConnectionString("Database")
    ?? throw new InvalidOperationException("Configure ConnectionStrings__Database before starting.");
if (string.IsNullOrWhiteSpace(connection))
    throw new InvalidOperationException("Configure ConnectionStrings__Database before starting.");
builder.Services.AddDbContext<StarterDb>(options => options.UseNpgsql(connection));
builder.Services.AddTaskSlices();

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.MapGet("/health/live", () => Results.Ok(new { status = "alive" }));
app.MapHealthChecks("/health/ready");

// This is a sample API, not a complete authentication/authorization implementation.
if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Demo:EnableEndpoints"))
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.MapTaskSlices();
}

app.Run();

public partial class Program { }
