using Microsoft.EntityFrameworkCore;
using PaikariFlow.Api;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(
    builder.Configuration.GetConnectionString("Database")
    ?? "Host=127.0.0.1;Port=5432;Database=paikariflow;Username=paikariflow;Timeout=2;Command Timeout=2"));
builder.Services.AddScoped<IDatabaseProbe, DatabaseProbe>();
var app = builder.Build();
app.UseExceptionHandler();
if (app.Environment.IsDevelopment()) app.MapOpenApi();
app.MapGet("/health/live", () => Results.Ok(new { status = "alive" }));
app.MapGet("/api/v1/status", async (IDatabaseProbe probe, CancellationToken ct) =>
{
    var state = await probe.CheckAsync(ct);
    return Results.Json(new StatusResponse("PaikariFlow", "1", state.Ready ? "ready" : "degraded", state.Database, state.Schema),
        statusCode: state.Ready ? 200 : 503);
});
app.Run();
public partial class Program { }
