using Microsoft.EntityFrameworkCore;
using RestaurantApi.Data;
using RestaurantApi.Endpoints;
using RestaurantApi.Errors;
using RestaurantApi.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Datenbank (SQLite) und fachliche Services pro HTTP-Anfrage (Scoped) registrieren
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<MenuService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<ReportService>();

// Automatische DTO-Validierung, einheitliche ProblemDetails-Fehler und OpenAPI aktivieren
builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddOpenApi();

var app = builder.Build();

// Globale Fehlerbehandlung und Auslieferung des Frontends aus wwwroot/ (index.html als Startseite)
app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    // In Development: ausstehende Migrationen automatisch anwenden und Start-Menü seeden
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
    await DbSeeder.SeedAsync(db);

    // OpenAPI-Spezifikation (/openapi/v1.json) und Scalar-Testoberfläche (/scalar/v1)
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Gruppierte Minimal-API-Endpunkte registrieren
app.MapMenuEndpoints();
app.MapOrderEndpoints();
app.MapReportEndpoints();

app.Run();
