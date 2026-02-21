using NearMiss.Reporting.Features.Incidents.Domain;

namespace NearMiss.Reporting.Features.Incidents.DTOs;

public record CreateIncidentRequest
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

public record UpdateIncidentRequest
{
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Guid CategoryId { get; init; }
    public IncidentSeverity Severity { get; init; }
    public DateTime IncidentDateTime { get; init; }
    public LocationRequest Location { get; init; } = null!;
    public string? ImmediateActionsTaken { get; init; }
}

public record LocationRequest
{
    public string Site { get; init; } = string.Empty;
    public string? Area { get; init; }
    public string? SpecificLocation { get; init; }
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }
    public string? Address { get; init; }
    public string? Postcode { get; init; }
}

public record WitnessRequest
{
    public string Name { get; init; } = string.Empty;
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? Department { get; init; }
    public string? Statement { get; init; }
}

public record PhotoRequest
{
    public string FileName { get; init; } = string.Empty;
    public string Base64Content { get; init; } = string.Empty;
    public string? Caption { get; init; }
}

public record IncidentResponse
{
    public Guid Id { get; init; }
    public string ReferenceNumber { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Guid CategoryId { get; init; }
    public string? CategoryName { get; init; }
    public string? CategoryColor { get; init; }
    public IncidentSeverity Severity { get; init; }
    public string SeverityLabel { get; init; } = string.Empty;
    public IncidentStatus Status { get; init; }
    public string StatusLabel { get; init; } = string.Empty;
    public DateTime IncidentDateTime { get; init; }
    public DateTime ReportedDateTime { get; init; }
    public LocationResponse Location { get; init; } = null!;
    public ReporterResponse? Reporter { get; init; }
    public string? ImmediateActionsTaken { get; init; }
    public string? RootCause { get; init; }
    public string? ResolutionNotes { get; init; }
    public List<PhotoResponse> Photos { get; init; } = [];
    public List<WitnessResponse> Witnesses { get; init; } = [];
    public List<CorrectiveActionResponse> CorrectiveActions { get; init; } = [];
    public DateTime CreatedAt { get; init; }
}

public record LocationResponse
{
    public string Site { get; init; } = string.Empty;
    public string? Area { get; init; }
    public string? SpecificLocation { get; init; }
    public double? Latitude { get; init; }
    public double? Longitude { get; init; }
    public string FullAddress { get; init; } = string.Empty;
    public bool HasCoordinates { get; init; }
}

public record ReporterResponse
{
    public Guid? Id { get; init; }
    public string? Name { get; init; }
    public string? Email { get; init; }
    public string? Department { get; init; }
    public bool IsAnonymous { get; init; }
}

public record PhotoResponse
{
    public Guid Id { get; init; }
    public string FileName { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public string? Caption { get; init; }
    public DateTime UploadedAt { get; init; }
}

public record WitnessResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Department { get; init; }
    public string? Statement { get; init; }
}

public record CorrectiveActionResponse
{
    public Guid Id { get; init; }
    public string Description { get; init; } = string.Empty;
    public string? AssignedTo { get; init; }
    public DateTime? DueDate { get; init; }
    public bool IsCompleted { get; init; }
}

public record PaginatedResponse<T>
{
    public List<T> Items { get; init; } = [];
    public int TotalCount { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
    public int TotalPages { get; init; }
    public bool HasNextPage { get; init; }
    public bool HasPreviousPage { get; init; }
}
