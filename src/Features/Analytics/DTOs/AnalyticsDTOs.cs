using NearMiss.Reporting.Features.Incidents.Domain;

namespace NearMiss.Reporting.Features.Analytics.DTOs;

public record DashboardStatsResponse
{
    public int TotalIncidents { get; init; }
    public int IncidentsThisMonth { get; init; }
    public int IncidentsThisWeek { get; init; }
    public int OpenIncidents { get; init; }
    public int ClosedIncidents { get; init; }
    public double AverageResolutionDays { get; init; }
    public TrendComparison PreviousPeriodComparison { get; init; } = null!;
}

public record TrendComparison
{
    public int TotalIncidentsChange { get; init; }
    public double TotalIncidentsChangePercent { get; init; }
    public string Trend { get; init; } = "stable";
}

public record IncidentsByStatusResponse { public List<StatusCountItem> Items { get; init; } = []; }
public record StatusCountItem { public IncidentStatus Status { get; init; } public string StatusLabel { get; init; } = string.Empty; public int Count { get; init; } public double Percentage { get; init; } }

public record IncidentsByCategoryResponse { public List<CategoryCountItem> Items { get; init; } = []; }
public record CategoryCountItem { public Guid CategoryId { get; init; } public string CategoryName { get; init; } = string.Empty; public string CategoryColor { get; init; } = string.Empty; public int Count { get; init; } public double Percentage { get; init; } }

public record IncidentsBySeverityResponse { public List<SeverityCountItem> Items { get; init; } = []; }
public record SeverityCountItem { public IncidentSeverity Severity { get; init; } public string SeverityLabel { get; init; } = string.Empty; public string Color { get; init; } = string.Empty; public int Count { get; init; } public double Percentage { get; init; } }

public record IncidentTrendResponse { public List<TrendDataPoint> DataPoints { get; init; } = []; public DateTime StartDate { get; init; } public DateTime EndDate { get; init; } }
public record TrendDataPoint { public DateTime Date { get; init; } public string Label { get; init; } = string.Empty; public int Count { get; init; } public int CumulativeCount { get; init; } public int? MovingAverage7 { get; init; } }

public record TimeHeatMapResponse { public List<HourlyCount> ByHour { get; init; } = []; public List<DailyCount> ByDayOfWeek { get; init; } = []; }
public record HourlyCount { public int Hour { get; init; } public string Label { get; init; } = string.Empty; public int Count { get; init; } }
public record DailyCount { public int DayOfWeek { get; init; } public string Label { get; init; } = string.Empty; public int Count { get; init; } }

public record IncidentsByLocationResponse { public List<LocationCountItem> Items { get; init; } = []; }
public record LocationCountItem { public string Site { get; init; } = string.Empty; public string? Area { get; init; } public int Count { get; init; } public double? Latitude { get; init; } public double? Longitude { get; init; } }
