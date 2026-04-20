using FieldServiceScheduling.Application.Commands.AssignTechnician;
using FieldServiceScheduling.Infrastructure.DependencyInjection;
using FieldServiceScheduling.Infrastructure.Persistence;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

// ── Application ──────────────────────────────────────────────────────────────
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(AssignTechnicianCommandHandler).Assembly));

// ── Infrastructure ────────────────────────────────────────────────────────────
var useInMemory = builder.Environment.IsDevelopment() &&
                  builder.Configuration.GetValue<bool>("UseInMemory");

builder.Services.AddInfrastructure(builder.Configuration, useInMemory);

// ── API ───────────────────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ── Health Checks ─────────────────────────────────────────────────────────────
var healthBuilder = builder.Services.AddHealthChecks();
if (!useInMemory)
    healthBuilder.AddDbContextCheck<FieldServiceDbContext>("sql-server");

// ─────────────────────────────────────────────────────────────────────────────
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResultStatusCodes =
    {
        [HealthStatus.Healthy] = StatusCodes.Status200OK,
        [HealthStatus.Degraded] = StatusCodes.Status200OK,
        [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable
    }
});

// Auto-migrate on startup when using SQL Server
if (!useInMemory)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<FieldServiceDbContext>();
    await db.Database.EnsureCreatedAsync();
}

await app.RunAsync();

// Exposed for WebApplicationFactory in integration tests
public partial class Program;
