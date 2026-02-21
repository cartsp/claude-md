using MediatR;
using NearMiss.Reporting.Features.Incidents.Domain;
using NearMiss.Reporting.Features.Incidents.DTOs;

namespace NearMiss.Reporting.Features.Incidents.Queries;

public record GetIncidentByIdQuery : IRequest<IncidentResponse?> { public Guid Id { get; init; } }
public record GetAllIncidentsQuery : IRequest<List<IncidentResponse>>;
public record GetFilteredIncidentsQuery : IRequest<PaginatedResponse<IncidentResponse>>
{
    public IncidentStatus? Status { get; init; }
    public Guid? CategoryId { get; init; }
    public IncidentSeverity? Severity { get; init; }
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public string? SearchTerm { get; init; }
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 20;
}
public record GetRecentIncidentsQuery : IRequest<List<IncidentResponse>> { public int Count { get; init; } = 10; }
