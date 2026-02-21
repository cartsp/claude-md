using MediatR;
using NearMiss.Reporting.Features.Analytics.DTOs;
using NearMiss.Reporting.Features.Categories.Domain;
using NearMiss.Reporting.Features.Incidents.Domain;

namespace NearMiss.Reporting.Features.Analytics.Queries;

public class GetDashboardStatsQueryHandler : IRequestHandler<GetDashboardStatsQuery, DashboardStatsResponse>
{
    private readonly IIncidentRepository _repo;
    public GetDashboardStatsQueryHandler(IIncidentRepository repo) => _repo = repo;
    public async Task<DashboardStatsResponse> Handle(GetDashboardStatsQuery request, CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        // Get all incidents first (we'll filter in memory for accurate counts)
        var allIncidents = await _repo.GetAllAsync(ct);

        // Filter by date range if provided
        List<Incident> incidents;
        int previousTotal;
        int? change = null;
        double? changePercent = null;
        string trend = "stable";

        if (request.StartDate.HasValue && request.EndDate.HasValue)
        {
            var startDate = request.StartDate.Value;
            var endDate = request.EndDate.Value;

            incidents = allIncidents
                .Where(i => i.IncidentDateTime >= startDate && i.IncidentDateTime <= endDate)
                .ToList();

            // Calculate the previous equivalent period for comparison
            var periodDays = (endDate - startDate).Days;
            if (periodDays > 0 && startDate.AddDays(-periodDays) > DateTime.MinValue)
            {
                var previousPeriodStart = startDate.AddDays(-periodDays);
                previousTotal = allIncidents.Count(i => i.IncidentDateTime >= previousPeriodStart && i.IncidentDateTime < startDate);
                change = incidents.Count - previousTotal;
                changePercent = previousTotal > 0 ? (double)change.Value / previousTotal * 100 : (incidents.Count > 0 ? 100 : 0);
                trend = change > 0 ? "up" : change < 0 ? "down" : "stable";
            }
            else
            {
                previousTotal = 0;
            }
        }
        else
        {
            incidents = allIncidents.ToList();
            previousTotal = 0;
        }

        var total = incidents.Count;

        // This month and week (calculated from incident dates, not report dates)
        var thisMonth = new DateTime(now.Year, now.Month, 1);
        var thisWeek = now.AddDays(-(int)now.DayOfWeek).Date;
        var monthCount = incidents.Count(i => i.IncidentDateTime >= thisMonth);
        var weekCount = incidents.Count(i => i.IncidentDateTime >= thisWeek);

        // Status counts from filtered data
        var openCount = incidents.Count(i => i.Status is IncidentStatus.Draft or IncidentStatus.Submitted or IncidentStatus.UnderReview or IncidentStatus.Investigation);
        var closedCount = incidents.Count(i => i.Status == IncidentStatus.Closed);

        // Average resolution from filtered resolved incidents
        var resolved = incidents.Where(i => i.ResolvedAt.HasValue).ToList();
        var avgDays = resolved.Count > 0 ? resolved.Average(i => (i.ResolvedAt!.Value - i.ReportedDateTime).TotalDays) : 0;

        return new()
        {
            TotalIncidents = total,
            IncidentsThisMonth = monthCount,
            IncidentsThisWeek = weekCount,
            OpenIncidents = openCount,
            ClosedIncidents = closedCount,
            AverageResolutionDays = Math.Round(avgDays, 1),
            PreviousPeriodComparison = new()
            {
                TotalIncidentsChange = change ?? 0,
                TotalIncidentsChangePercent = Math.Round(changePercent ?? 0, 1),
                Trend = trend
            }
        };
    }
}

public class GetIncidentsByStatusQueryHandler : IRequestHandler<GetIncidentsByStatusQuery, IncidentsByStatusResponse>
{
    private readonly IIncidentRepository _repo;
    public GetIncidentsByStatusQueryHandler(IIncidentRepository repo) => _repo = repo;
    public async Task<IncidentsByStatusResponse> Handle(GetIncidentsByStatusQuery request, CancellationToken ct)
    {
        var allIncidents = await _repo.GetAllAsync(ct);

        // Filter by date range if provided
        var incidents = (request.StartDate.HasValue && request.EndDate.HasValue)
            ? allIncidents.Where(i => i.IncidentDateTime >= request.StartDate.Value && i.IncidentDateTime <= request.EndDate.Value).ToList()
            : allIncidents;

        var total = incidents.Count;

        return new()
        {
            Items = Enum.GetValues<IncidentStatus>().Select(s =>
            {
                var count = incidents.Count(i => i.Status == s);
                return new StatusCountItem
                {
                    Status = s,
                    StatusLabel = s.ToString(),
                    Count = count,
                    Percentage = total > 0 ? Math.Round((double)count / total * 100, 1) : 0
                };
            }).ToList()
        };
    }
}

public class GetIncidentsByCategoryQueryHandler : IRequestHandler<GetIncidentsByCategoryQuery, IncidentsByCategoryResponse>
{
    private readonly IIncidentRepository _repo;
    private readonly ICategoryRepository _catRepo;
    public GetIncidentsByCategoryQueryHandler(IIncidentRepository repo, ICategoryRepository catRepo) { _repo = repo; _catRepo = catRepo; }
    public async Task<IncidentsByCategoryResponse> Handle(GetIncidentsByCategoryQuery request, CancellationToken ct)
    {
        var allIncidents = await _repo.GetAllAsync(ct);
        var cats = await _catRepo.GetAllAsync(ct);
        var catDict = cats.ToDictionary(c => c.Id);

        // Filter by date range if provided
        var incidents = (request.StartDate.HasValue && request.EndDate.HasValue)
            ? allIncidents.Where(i => i.IncidentDateTime >= request.StartDate.Value && i.IncidentDateTime <= request.EndDate.Value).ToList()
            : allIncidents;

        var total = incidents.Count;

        var counts = incidents
            .Where(i => i.CategoryId != Guid.Empty)
            .GroupBy(i => i.CategoryId)
            .ToDictionary(g => g.Key, g => g.Count());

        return new()
        {
            Items = counts.OrderByDescending(x => x.Value).Select(kvp =>
            {
                catDict.TryGetValue(kvp.Key, out var c);
                return new CategoryCountItem
                {
                    CategoryId = kvp.Key,
                    CategoryName = c?.Name ?? "Unknown",
                    CategoryColor = c?.Color ?? "#6B7280",
                    Count = kvp.Value,
                    Percentage = total > 0 ? Math.Round((double)kvp.Value / total * 100, 1) : 0
                };
            }).ToList()
        };
    }
}

public class GetIncidentsBySeverityQueryHandler : IRequestHandler<GetIncidentsBySeverityQuery, IncidentsBySeverityResponse>
{
    private readonly IIncidentRepository _repo;
    public GetIncidentsBySeverityQueryHandler(IIncidentRepository repo) => _repo = repo;
    public async Task<IncidentsBySeverityResponse> Handle(GetIncidentsBySeverityQuery request, CancellationToken ct)
    {
        var allIncidents = await _repo.GetAllAsync(ct);

        // Filter by date range if provided
        var incidents = (request.StartDate.HasValue && request.EndDate.HasValue)
            ? allIncidents.Where(i => i.IncidentDateTime >= request.StartDate.Value && i.IncidentDateTime <= request.EndDate.Value).ToList()
            : allIncidents;

        var total = incidents.Count;
        var colors = new Dictionary<IncidentSeverity, string>
        {
            [IncidentSeverity.Low] = "#22C55E",
            [IncidentSeverity.Medium] = "#F59E0B",
            [IncidentSeverity.High] = "#F97316",
            [IncidentSeverity.Critical] = "#EF4444"
        };

        return new()
        {
            Items = Enum.GetValues<IncidentSeverity>().Select(s =>
            {
                var count = incidents.Count(i => i.Severity == s);
                return new SeverityCountItem
                {
                    Severity = s,
                    SeverityLabel = s.ToString(),
                    Color = colors.GetValueOrDefault(s, "#6B7280"),
                    Count = count,
                    Percentage = total > 0 ? Math.Round((double)count / total * 100, 1) : 0
                };
            }).ToList()
        };
    }
}

public class GetIncidentTrendQueryHandler : IRequestHandler<GetIncidentTrendQuery, IncidentTrendResponse>
{
    private readonly IIncidentRepository _repo;
    public GetIncidentTrendQueryHandler(IIncidentRepository repo) => _repo = repo;
    public async Task<IncidentTrendResponse> Handle(GetIncidentTrendQuery request, CancellationToken ct)
    {
        var incidents = await _repo.GetByDateRangeAsync(request.StartDate, request.EndDate, ct);
        var points = new List<TrendDataPoint>();
        var cumulative = 0;
        var window = new Queue<int>();
        for (var date = request.StartDate.Date; date <= request.EndDate.Date; date = date.AddDays(1))
        {
            var count = incidents.Count(i => i.IncidentDateTime.Date == date);
            cumulative += count;
            window.Enqueue(count);
            if (window.Count > 7) window.Dequeue();
            points.Add(new() { Date = date, Label = date.ToString("MMM dd"), Count = count, CumulativeCount = cumulative, MovingAverage7 = window.Count > 0 ? (int)Math.Round(window.Average()) : null });
        }
        return new() { DataPoints = points, StartDate = request.StartDate, EndDate = request.EndDate };
    }
}

public class GetTimeHeatMapQueryHandler : IRequestHandler<GetTimeHeatMapQuery, TimeHeatMapResponse>
{
    private readonly IIncidentRepository _repo;
    public GetTimeHeatMapQueryHandler(IIncidentRepository repo) => _repo = repo;
    public async Task<TimeHeatMapResponse> Handle(GetTimeHeatMapQuery request, CancellationToken ct)
    {
        var allIncidents = await _repo.GetAllAsync(ct);

        // Filter by date range if provided
        var incidents = (request.StartDate.HasValue && request.EndDate.HasValue)
            ? allIncidents.Where(i => i.IncidentDateTime >= request.StartDate.Value && i.IncidentDateTime <= request.EndDate.Value).ToList()
            : allIncidents;

        var dayNames = new[] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };

        return new()
        {
            ByHour = Enumerable.Range(0, 24).Select(h => new HourlyCount
            {
                Hour = h,
                Label = $"{h:D2}:00",
                Count = incidents.Count(i => i.IncidentDateTime.Hour == h)
            }).ToList(),
            ByDayOfWeek = Enumerable.Range(0, 7).Select(d => new DailyCount
            {
                DayOfWeek = d,
                Label = dayNames[d],
                Count = incidents.Count(i => (int)i.IncidentDateTime.DayOfWeek == d)
            }).ToList()
        };
    }
}

public class GetIncidentsByLocationQueryHandler : IRequestHandler<GetIncidentsByLocationQuery, IncidentsByLocationResponse>
{
    private readonly IIncidentRepository _repo;
    public GetIncidentsByLocationQueryHandler(IIncidentRepository repo) => _repo = repo;
    public async Task<IncidentsByLocationResponse> Handle(GetIncidentsByLocationQuery request, CancellationToken ct)
    {
        var allIncidents = await _repo.GetAllAsync(ct);

        // Filter by date range if provided
        var incidents = (request.StartDate.HasValue && request.EndDate.HasValue)
            ? allIncidents.Where(i => i.IncidentDateTime >= request.StartDate.Value && i.IncidentDateTime <= request.EndDate.Value).ToList()
            : allIncidents;

        return new()
        {
            Items = incidents
                .GroupBy(i => i.Location.Site)
                .Select(g => new LocationCountItem
                {
                    Site = g.Key,
                    Count = g.Count(),
                    Latitude = g.FirstOrDefault()?.Location.Latitude,
                    Longitude = g.FirstOrDefault()?.Location.Longitude
                })
                .OrderByDescending(x => x.Count)
                .Take(request.Limit)
                .ToList()
        };
    }
}
