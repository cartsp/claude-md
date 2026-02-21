using MediatR;
using NearMiss.Reporting.Features.Analytics.DTOs;

namespace NearMiss.Reporting.Features.Analytics.Queries;

public record GetDashboardStatsQuery : IRequest<DashboardStatsResponse>
{
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
}

public record GetIncidentsByStatusQuery : IRequest<IncidentsByStatusResponse>
{
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
}

public record GetIncidentsByCategoryQuery : IRequest<IncidentsByCategoryResponse>
{
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
}

public record GetIncidentsBySeverityQuery : IRequest<IncidentsBySeverityResponse>
{
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
}

public record GetIncidentTrendQuery : IRequest<IncidentTrendResponse>
{
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
}

public record GetTimeHeatMapQuery : IRequest<TimeHeatMapResponse>
{
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
}

public record GetIncidentsByLocationQuery : IRequest<IncidentsByLocationResponse>
{
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public int Limit { get; init; } = 20;
}
