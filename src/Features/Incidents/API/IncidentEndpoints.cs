using MediatR;
using NearMiss.Reporting.Features.Incidents.Commands;
using NearMiss.Reporting.Features.Incidents.Domain;
using NearMiss.Reporting.Features.Incidents.DTOs;
using NearMiss.Reporting.Features.Incidents.Queries;

namespace NearMiss.Reporting.Features.Incidents.API;

public static class IncidentEndpoints
{
    public static void MapIncidentEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/incidents").WithTags("Incidents");

        g.MapGet("/", async (IMediator m, IncidentStatus? status, Guid? categoryId, IncidentSeverity? severity, DateTime? startDate, DateTime? endDate, string? searchTerm, int page = 1, int pageSize = 20, CancellationToken ct = default) =>
            Results.Ok(await m.Send(new GetFilteredIncidentsQuery { Status = status, CategoryId = categoryId, Severity = severity, StartDate = startDate, EndDate = endDate, SearchTerm = searchTerm, Page = page, PageSize = pageSize }, ct)))
            .WithName("GetIncidents");

        g.MapGet("/{id:guid}", async (Guid id, IMediator m, CancellationToken ct) =>
        {
            var result = await m.Send(new GetIncidentByIdQuery { Id = id }, ct);
            return result is null ? Results.NotFound() : Results.Ok(result);
        }).WithName("GetIncidentById");

        g.MapGet("/recent", async (IMediator m, int count = 10, CancellationToken ct = default) =>
            Results.Ok(await m.Send(new GetRecentIncidentsQuery { Count = count }, ct)))
            .WithName("GetRecentIncidents");

        g.MapPost("/", async (CreateIncidentRequest r, IMediator m, CancellationToken ct) =>
        {
            var result = await m.Send(new CreateIncidentCommand { Title = r.Title, Description = r.Description, CategoryId = r.CategoryId, Severity = r.Severity, IncidentDateTime = r.IncidentDateTime, Location = r.Location, ReporterId = r.ReporterId, ReporterName = r.ReporterName, ReporterEmail = r.ReporterEmail, ReporterPhone = r.ReporterPhone, ReporterDepartment = r.ReporterDepartment, IsAnonymous = r.IsAnonymous, ImmediateActionsTaken = r.ImmediateActionsTaken, Witnesses = r.Witnesses, Photos = r.Photos }, ct);
            return Results.Created($"/api/incidents/{result.Id}", result);
        }).WithName("CreateIncident");

        g.MapPost("/{id:guid}/submit", async (Guid id, IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new SubmitIncidentCommand { Id = id }, ct)))
            .WithName("SubmitIncident");

        g.MapPost("/{id:guid}/review", async (Guid id, ReviewRequest r, IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new StartReviewCommand { Id = id, ReviewedBy = r.ReviewedBy }, ct)))
            .WithName("StartReview");

        g.MapPost("/{id:guid}/investigate", async (Guid id, InvestigateRequest r, IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new StartInvestigationCommand { Id = id, AssignedToId = r.AssignedToId, AssignedToName = r.AssignedToName }, ct)))
            .WithName("StartInvestigation");

        g.MapPost("/{id:guid}/resolve", async (Guid id, ResolveRequest r, IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new ResolveIncidentCommand { Id = id, ResolutionNotes = r.ResolutionNotes }, ct)))
            .WithName("ResolveIncident");

        g.MapPost("/{id:guid}/close", async (Guid id, IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new CloseIncidentCommand { Id = id }, ct)))
            .WithName("CloseIncident");

        g.MapDelete("/{id:guid}", async (Guid id, IMediator m, CancellationToken ct) =>
        {
            await m.Send(new DeleteIncidentCommand { Id = id }, ct);
            return Results.NoContent();
        }).WithName("DeleteIncident");
    }
}

public record ReviewRequest(string ReviewedBy);
public record InvestigateRequest(Guid AssignedToId, string AssignedToName);
public record ResolveRequest(string ResolutionNotes);
