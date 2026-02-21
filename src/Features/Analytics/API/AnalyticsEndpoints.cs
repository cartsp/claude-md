using MediatR;
using NearMiss.Reporting.Features.Analytics.Queries;

namespace NearMiss.Reporting.Features.Analytics.API;

public static class AnalyticsEndpoints
{
    public static void MapAnalyticsEndpoints(this IEndpointRouteBuilder app)
    {
        var g = app.MapGroup("/api/analytics").WithTags("Analytics");

        g.MapGet("/dashboard", async (
            IMediator m,
            DateTime? startDate,
            DateTime? endDate,
            CancellationToken ct) =>
        {
            var query = new GetDashboardStatsQuery
            {
                StartDate = startDate,
                EndDate = endDate
            };
            return Results.Ok(await m.Send(query, ct));
        })
        .WithName("GetDashboardStats");

        g.MapGet("/by-status", async (
            IMediator m,
            DateTime? startDate,
            DateTime? endDate,
            CancellationToken ct) =>
        {
            var query = new GetIncidentsByStatusQuery
            {
                StartDate = startDate,
                EndDate = endDate
            };
            return Results.Ok(await m.Send(query, ct));
        })
        .WithName("GetIncidentsByStatus");

        g.MapGet("/by-category", async (
            IMediator m,
            DateTime? startDate,
            DateTime? endDate,
            CancellationToken ct) =>
        {
            var query = new GetIncidentsByCategoryQuery
            {
                StartDate = startDate,
                EndDate = endDate
            };
            return Results.Ok(await m.Send(query, ct));
        })
        .WithName("GetIncidentsByCategory");

        g.MapGet("/by-severity", async (
            IMediator m,
            DateTime? startDate,
            DateTime? endDate,
            CancellationToken ct) =>
        {
            var query = new GetIncidentsBySeverityQuery
            {
                StartDate = startDate,
                EndDate = endDate
            };
            return Results.Ok(await m.Send(query, ct));
        })
        .WithName("GetIncidentsBySeverity");

        g.MapGet("/trend", async (
            IMediator m,
            DateTime startDate,
            DateTime endDate,
            CancellationToken ct) =>
        {
            var query = new GetIncidentTrendQuery
            {
                StartDate = startDate,
                EndDate = endDate
            };
            return Results.Ok(await m.Send(query, ct));
        })
        .WithName("GetIncidentTrend");

        g.MapGet("/time-heatmap", async (
            IMediator m,
            DateTime? startDate,
            DateTime? endDate,
            CancellationToken ct) =>
        {
            var query = new GetTimeHeatMapQuery
            {
                StartDate = startDate,
                EndDate = endDate
            };
            return Results.Ok(await m.Send(query, ct));
        })
        .WithName("GetTimeHeatMap");

        g.MapGet("/by-location", async (
            IMediator m,
            DateTime? startDate,
            DateTime? endDate,
            int? limit,
            CancellationToken ct) =>
        {
            var query = new GetIncidentsByLocationQuery
            {
                StartDate = startDate,
                EndDate = endDate,
                Limit = limit ?? 20
            };
            return Results.Ok(await m.Send(query, ct));
        })
        .WithName("GetIncidentsByLocation");
    }
}
