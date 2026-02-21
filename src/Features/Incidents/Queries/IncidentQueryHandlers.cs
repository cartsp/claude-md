using MediatR;
using NearMiss.Reporting.Features.Categories.Domain;
using NearMiss.Reporting.Features.Incidents.Domain;
using NearMiss.Reporting.Features.Incidents.DTOs;

namespace NearMiss.Reporting.Features.Incidents.Queries;

public class GetIncidentByIdQueryHandler : IRequestHandler<GetIncidentByIdQuery, IncidentResponse?>
{
    private readonly IIncidentRepository _repo;
    private readonly ICategoryRepository _catRepo;
    public GetIncidentByIdQueryHandler(IIncidentRepository repo, ICategoryRepository catRepo) { _repo = repo; _catRepo = catRepo; }
    public async Task<IncidentResponse?> Handle(GetIncidentByIdQuery request, CancellationToken ct)
    {
        var incident = await _repo.GetByIdAsync(request.Id, ct);
        if (incident == null) return null;
        var cat = await _catRepo.GetByIdAsync(incident.CategoryId, ct);
        return MapToResponse(incident, cat);
    }
    private IncidentResponse MapToResponse(Incident i, IncidentCategory? c) => new()
    {
        Id = i.Id,
        ReferenceNumber = i.ReferenceNumber,
        Title = i.Title,
        Description = i.Description,
        CategoryId = i.CategoryId,
        CategoryName = c?.Name,
        CategoryColor = c?.Color,
        Severity = i.Severity,
        SeverityLabel = i.Severity.ToString(),
        Status = i.Status,
        StatusLabel = i.Status.ToString(),
        IncidentDateTime = i.IncidentDateTime,
        ReportedDateTime = i.ReportedDateTime,
        Location = new() { Site = i.Location.Site, Area = i.Location.Area, SpecificLocation = i.Location.SpecificLocation, Latitude = i.Location.Latitude, Longitude = i.Location.Longitude, FullAddress = i.Location.FullAddress, HasCoordinates = i.Location.HasCoordinates },
        Reporter = new() { Id = i.ReporterId, Name = i.IsAnonymous ? "Anonymous" : i.ReporterName, Email = i.IsAnonymous ? null : i.ReporterEmail, Department = i.IsAnonymous ? null : i.ReporterDepartment, IsAnonymous = i.IsAnonymous },
        ImmediateActionsTaken = i.ImmediateActionsTaken,
        RootCause = i.RootCause,
        ResolutionNotes = i.ResolutionNotes,
        Photos = i.Photos.Select(p => new PhotoResponse { Id = p.Id, FileName = p.FileName, Url = p.FilePath, Caption = p.Caption, UploadedAt = p.UploadedAt }).ToList(),
        CreatedAt = i.CreatedAt
    };
}

public class GetFilteredIncidentsQueryHandler : IRequestHandler<GetFilteredIncidentsQuery, PaginatedResponse<IncidentResponse>>
{
    private readonly IIncidentRepository _repo;
    private readonly ICategoryRepository _catRepo;
    public GetFilteredIncidentsQueryHandler(IIncidentRepository repo, ICategoryRepository catRepo) { _repo = repo; _catRepo = catRepo; }

    public async Task<PaginatedResponse<IncidentResponse>> Handle(GetFilteredIncidentsQuery request, CancellationToken ct)
    {
        var incidents = await _repo.GetAllAsync(ct);
        if (request.Status.HasValue) incidents = incidents.Where(i => i.Status == request.Status.Value).ToList();
        if (request.CategoryId.HasValue) incidents = incidents.Where(i => i.CategoryId == request.CategoryId.Value).ToList();
        if (request.Severity.HasValue) incidents = incidents.Where(i => i.Severity == request.Severity.Value).ToList();
        if (request.StartDate.HasValue) incidents = incidents.Where(i => i.IncidentDateTime >= request.StartDate.Value).ToList();
        if (request.EndDate.HasValue) incidents = incidents.Where(i => i.IncidentDateTime <= request.EndDate.Value).ToList();
        if (!string.IsNullOrWhiteSpace(request.SearchTerm)) { var term = request.SearchTerm.ToLower(); incidents = incidents.Where(i => i.Title.ToLower().Contains(term) || i.Description.ToLower().Contains(term) || i.ReferenceNumber.ToLower().Contains(term)).ToList(); }

        var total = incidents.Count;
        var paged = incidents.OrderByDescending(i => i.ReportedDateTime).Skip((request.Page - 1) * request.PageSize).Take(request.PageSize).ToList();
        var cats = await _catRepo.GetAllAsync(ct);
        var catDict = cats.ToDictionary(c => c.Id);
        var items = paged.Select(i => MapToResponse(i, catDict.GetValueOrDefault(i.CategoryId))).ToList();
        var totalPages = (int)Math.Ceiling(total / (double)request.PageSize);

        return new() { Items = items, TotalCount = total, Page = request.Page, PageSize = request.PageSize, TotalPages = totalPages, HasNextPage = request.Page < totalPages, HasPreviousPage = request.Page > 1 };
    }

    private IncidentResponse MapToResponse(Incident i, IncidentCategory? c) => new()
    {
        Id = i.Id,
        ReferenceNumber = i.ReferenceNumber,
        Title = i.Title,
        Description = i.Description,
        CategoryId = i.CategoryId,
        CategoryName = c?.Name,
        CategoryColor = c?.Color,
        Severity = i.Severity,
        SeverityLabel = i.Severity.ToString(),
        Status = i.Status,
        StatusLabel = i.Status.ToString(),
        IncidentDateTime = i.IncidentDateTime,
        ReportedDateTime = i.ReportedDateTime,
        Location = new() { Site = i.Location.Site, FullAddress = i.Location.FullAddress },
        Reporter = new() { Name = i.IsAnonymous ? "Anonymous" : i.ReporterName, IsAnonymous = i.IsAnonymous },
        Photos = i.Photos.Select(p => new PhotoResponse { Id = p.Id, FileName = p.FileName, Url = p.FilePath, Caption = p.Caption, UploadedAt = p.UploadedAt }).ToList(),
        CreatedAt = i.CreatedAt
    };
}
