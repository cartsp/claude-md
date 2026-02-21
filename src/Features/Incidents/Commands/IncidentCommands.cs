using MediatR;
using NearMiss.Reporting.Features.Incidents.Domain;
using NearMiss.Reporting.Features.Incidents.DTOs;

namespace NearMiss.Reporting.Features.Incidents.Commands;

public record CreateIncidentCommand : IRequest<IncidentResponse>
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Guid CategoryId { get; init; }
    public IncidentSeverity Severity { get; init; }
    public DateTime IncidentDateTime { get; init; }
    public LocationRequest Location { get; init; } = null!;
    public Guid? ReporterId { get; init; }
    public string? ReporterName { get; init; }
    public string? ReporterEmail { get; init; }
    public string? ReporterPhone { get; init; }
    public string? ReporterDepartment { get; init; }
    public bool IsAnonymous { get; init; }
    public string? ImmediateActionsTaken { get; init; }
    public List<WitnessRequest>? Witnesses { get; init; }
    public List<PhotoRequest>? Photos { get; init; }
}

public record UpdateIncidentCommand : IRequest<IncidentResponse>
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Guid CategoryId { get; init; }
    public IncidentSeverity Severity { get; init; }
    public DateTime IncidentDateTime { get; init; }
    public LocationRequest Location { get; init; } = null!;
}

public record SubmitIncidentCommand : IRequest<IncidentResponse> { public Guid Id { get; init; } }
public record StartReviewCommand : IRequest<IncidentResponse> { public Guid Id { get; init; } public string ReviewedBy { get; init; } = string.Empty; }
public record StartInvestigationCommand : IRequest<IncidentResponse> { public Guid Id { get; init; } public Guid AssignedToId { get; init; } public string AssignedToName { get; init; } = string.Empty; }
public record SetRootCauseCommand : IRequest<IncidentResponse> { public Guid Id { get; init; } public string RootCause { get; init; } = string.Empty; }
public record ResolveIncidentCommand : IRequest<IncidentResponse> { public Guid Id { get; init; } public string ResolutionNotes { get; init; } = string.Empty; }
public record CloseIncidentCommand : IRequest<IncidentResponse> { public Guid Id { get; init; } }
public record DeleteIncidentCommand : IRequest<bool> { public Guid Id { get; init; } }
