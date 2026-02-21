using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NearMiss.Reporting.Features.Analytics.API;
using NearMiss.Reporting.Features.Categories.API;
using NearMiss.Reporting.Features.Categories.Domain;
using NearMiss.Reporting.Features.Categories.Infrastructure;
using NearMiss.Reporting.Features.Categories.Validators;
using NearMiss.Reporting.Features.Incidents.API;
using NearMiss.Reporting.Features.Incidents.Domain;
using NearMiss.Reporting.Features.Incidents.Infrastructure;
using NearMiss.Reporting.Features.Incidents.Validators;
using NearMiss.Reporting.Shared.API;
using NearMiss.Reporting.Shared.Infrastructure.Behaviors;
using NearMiss.Reporting.Shared.Infrastructure.Persistence;
using Scalar.AspNetCore;
using Serilog;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/nearmiss-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=nearmiss.db"));

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
builder.Services.AddValidatorsFromAssemblyContaining<CreateIncidentRequestValidator>();
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

builder.Services.AddScoped<IIncidentRepository, IncidentRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

// Configure JSON serialization for minimal APIs to accept string enums
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddOpenApi();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
    await SeedDataAsync(dbContext);
}

app.UseExceptionHandling();
app.UseCors();

// Serve uploaded photos
var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
if (!Directory.Exists(uploadsPath))
{
    Directory.CreateDirectory(uploadsPath);
}
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads"
});

// Serve React static files (from wwwroot when published, or client/dist in development)
var reactDistPath = app.Environment.IsDevelopment()
    ? Path.Combine(Directory.GetCurrentDirectory(), "..", "client", "dist")
    : Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");

if (Directory.Exists(reactDistPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(reactDistPath),
        RequestPath = ""
    });
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "Near Miss Reporting API";
        options.OpenApiRoutePattern = "/openapi/v1.json";
    });
}

app.MapIncidentEndpoints();
app.MapCategoryEndpoints();
app.MapAnalyticsEndpoints();

// SPA fallback - serve React index.html for all non-API routes (client-side routing)
var reactIndexPath = app.Environment.IsDevelopment()
    ? Path.Combine(Directory.GetCurrentDirectory(), "..", "client", "dist", "index.html")
    : Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "index.html");

if (File.Exists(reactIndexPath))
{
    app.MapFallback(async (context) =>
    {
        context.Response.ContentType = "text/html";
        await context.Response.SendFileAsync(reactIndexPath);
    });
}

app.Run();

static async Task SeedDataAsync(AppDbContext dbContext)
{
    if (await dbContext.Categories.AnyAsync()) return;

    var categories = new List<IncidentCategory>
    {
        new("Arc Flash", "Electrical arc flash incidents", "#EF4444", "zap", 1),
        new("Electrical Contact", "Direct contact with energized equipment", "#DC2626", "plug", 2),
        new("Slip/Trip/Fall", "Slips, trips, and falls", "#F59E0B", "alert-triangle", 3),
        new("Equipment Failure", "Equipment malfunction", "#3B82F6", "tool", 4),
        new("Vehicle Incident", "Vehicle and mobile equipment incidents", "#8B5CF6", "truck", 5),
        new("Environmental", "Weather and environmental hazards", "#10B981", "cloud-rain", 6),
        new("Working at Height", "Falls from height incidents", "#EC4899", "trending-up", 7),
        new("Manual Handling", "Lifting and handling incidents", "#6366F1", "package", 8),
        new("Fire/Explosion", "Fire or explosion incidents", "#F97316", "flame", 9),
        new("Other", "Other incident types", "#6B7280", "more-horizontal", 10)
    };

    await dbContext.Categories.AddRangeAsync(categories);
    await dbContext.SaveChangesAsync();

    var random = new Random(42);
    var incidents = new List<Incident>();
    var sites = new[] { "Belfast Depot", "Derry Substation", "Lisburn Control", "Newry Service", "Armagh Base", "Omagh Warehouse", "Craigavon Workshop" };
    var areas = new[] { "Main Building", "Switch Room", "Yard", "Control Room", "Workshop", "Office", "Car Park" };

    for (int i = 0; i < 100; i++)
    {
        var category = categories[random.Next(categories.Count)];
        var incidentDate = DateTime.UtcNow.AddDays(-random.Next(0, 365)).AddHours(random.Next(0, 24));
        var location = new IncidentLocation(
            sites[random.Next(sites.Length)],
            areas[random.Next(areas.Length)],
            $"Zone {random.Next(1, 10)}",
            54.5 + random.NextDouble() * 0.5,
            -6.5 + random.NextDouble());

        var incident = Incident.Create(
            $"Near miss incident #{i + 1}",
            $"Description of near miss incident that occurred at {location.Site}. This is a sample incident for demonstration purposes.",
            category.Id,
            (IncidentSeverity)random.Next(1, 5),
            incidentDate,
            location,
            reporterName: $"{new[] { "James", "Patrick", "Sarah", "Emma" }[random.Next(4)]} {new[] { "Murphy", "Kelly", "O'Brien" }[random.Next(3)]}",
            reporterDepartment: new[] { "Operations", "Maintenance", "Engineering" }[random.Next(3)]);

        var statusRoll = random.Next(100);
        if (statusRoll > 10) { incident.Submit(); if (statusRoll > 30) { incident.StartReview("Safety Officer"); if (statusRoll > 60) { incident.StartInvestigation(Guid.NewGuid(), "Investigator"); if (statusRoll > 80) { incident.SetRootCause("Root cause identified"); incident.Resolve("Actions taken"); if (statusRoll > 95) incident.Close(); } } } }
        incidents.Add(incident);
    }

    await dbContext.Incidents.AddRangeAsync(incidents);
    await dbContext.SaveChangesAsync();
    Log.Information("Seeded {Categories} categories and {Incidents} incidents", categories.Count, incidents.Count);
}

public partial class Program { }
