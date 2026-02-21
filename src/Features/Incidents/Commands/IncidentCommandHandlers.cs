using MediatR;
using NearMiss.Reporting.Features.Categories.Domain;
using NearMiss.Reporting.Features.Incidents.Domain;
using NearMiss.Reporting.Features.Incidents.DTOs;
using NearMiss.Reporting.Shared.Domain;

namespace NearMiss.Reporting.Features.Incidents.Commands;

public class CreateIncidentCommandHandler : IRequestHandler<CreateIncidentCommand, IncidentResponse>
{
    private readonly IIncidentRepository _incidentRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly string _uploadPath;

    public CreateIncidentCommandHandler(IIncidentRepository incidentRepository, ICategoryRepository categoryRepository)
    {
        _incidentRepository = incidentRepository;
        _categoryRepository = categoryRepository;
        _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "photos");
        Directory.CreateDirectory(_uploadPath);
    }

    public async Task<IncidentResponse> Handle(CreateIncidentCommand request, CancellationToken ct)
    {
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, ct) ?? throw new DomainException("Category not found.");
        var location = new IncidentLocation(request.Location.Site, request.Location.Area, request.Location.SpecificLocation, request.Location.Latitude, request.Location.Longitude, request.Location.Address, request.Location.Postcode);

        var incident = Incident.Create(request.Title, request.Description, request.CategoryId, request.Severity, request.IncidentDateTime, location, request.ReporterId, request.ReporterName, request.ReporterEmail, request.ReporterPhone, request.ReporterDepartment, request.IsAnonymous, request.ImmediateActionsTaken);

        if (request.Witnesses != null)
            foreach (var w in request.Witnesses)
                incident.AddWitness(w.Name, w.Email, w.Phone, w.Department, w.Statement);

        if (request.Photos != null)
        {
            foreach (var photo in request.Photos)
            {
                var savedPhoto = await SavePhotoAsync(incident.Id, photo);
                incident.AddPhoto(savedPhoto.FileName, savedPhoto.FilePath, savedPhoto.ContentType, savedPhoto.FileSizeBytes, photo.Caption);
            }
        }

        await _incidentRepository.AddAsync(incident, ct);
        return MapToResponse(incident, category);
    }

    private async Task<(string FileName, string FilePath, string ContentType, long FileSizeBytes)> SavePhotoAsync(Guid incidentId, PhotoRequest photo)
    {
        // Extract content type from base64 data URL if present
        var base64Data = photo.Base64Content;
        var contentType = "image/jpeg"; // default

        if (base64Data.StartsWith("data:"))
        {
            var headerEnd = base64Data.IndexOf(";base64,");
            if (headerEnd > 5)
            {
                contentType = base64Data.Substring(5, headerEnd - 5);
                base64Data = base64Data.Substring(headerEnd + 8);
            }
        }

        var fileBytes = Convert.FromBase64String(base64Data);
        var extension = contentType switch
        {
            "image/png" => ".png",
            "image/gif" => ".gif",
            "image/webp" => ".webp",
            _ => ".jpg"
        };

        var fileName = $"{incidentId}_{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(_uploadPath, fileName);

        await File.WriteAllBytesAsync(filePath, fileBytes);

        return (photo.FileName, $"/uploads/photos/{fileName}", contentType, fileBytes.Length);
    }

    private IncidentResponse MapToResponse(Incident incident, IncidentCategory category) => new()
    {
        Id = incident.Id,
        ReferenceNumber = incident.ReferenceNumber,
        Title = incident.Title,
        Description = incident.Description,
        CategoryId = incident.CategoryId,
        CategoryName = category.Name,
        CategoryColor = category.Color,
        Severity = incident.Severity,
        SeverityLabel = incident.Severity.ToString(),
        Status = incident.Status,
        StatusLabel = incident.Status.ToString(),
        IncidentDateTime = incident.IncidentDateTime,
        ReportedDateTime = incident.ReportedDateTime,
        Location = new LocationResponse { Site = incident.Location.Site, Area = incident.Location.Area, SpecificLocation = incident.Location.SpecificLocation, Latitude = incident.Location.Latitude, Longitude = incident.Location.Longitude, FullAddress = incident.Location.FullAddress, HasCoordinates = incident.Location.HasCoordinates },
        Reporter = new ReporterResponse { Id = incident.ReporterId, Name = incident.IsAnonymous ? "Anonymous" : incident.ReporterName, Email = incident.IsAnonymous ? null : incident.ReporterEmail, Department = incident.IsAnonymous ? null : incident.ReporterDepartment, IsAnonymous = incident.IsAnonymous },
        ImmediateActionsTaken = incident.ImmediateActionsTaken,
        Photos = incident.Photos.Select(p => new PhotoResponse
        {
            Id = p.Id,
            FileName = p.FileName,
            Url = p.FilePath,
            Caption = p.Caption,
            UploadedAt = p.UploadedAt
        }).ToList(),
        CreatedAt = incident.CreatedAt
    };
}

public class SubmitIncidentCommandHandler : IRequestHandler<SubmitIncidentCommand, IncidentResponse>
{
    private readonly IIncidentRepository _repo;
    private readonly ICategoryRepository _catRepo;
    public SubmitIncidentCommandHandler(IIncidentRepository repo, ICategoryRepository catRepo) { _repo = repo; _catRepo = catRepo; }
    public async Task<IncidentResponse> Handle(SubmitIncidentCommand request, CancellationToken ct)
    {
        var incident = await _repo.GetByIdAsync(request.Id, ct) ?? throw new DomainException("Incident not found.");
        incident.Submit();
        await _repo.UpdateAsync(incident, ct);
        var cat = await _catRepo.GetByIdAsync(incident.CategoryId, ct);
        return MapToResponse(incident, cat);
    }
    private IncidentResponse MapToResponse(Incident i, IncidentCategory? c) => new() { Id = i.Id, ReferenceNumber = i.ReferenceNumber, Title = i.Title, Description = i.Description, CategoryId = i.CategoryId, CategoryName = c?.Name, CategoryColor = c?.Color, Severity = i.Severity, SeverityLabel = i.Severity.ToString(), Status = i.Status, StatusLabel = i.Status.ToString(), IncidentDateTime = i.IncidentDateTime, ReportedDateTime = i.ReportedDateTime, Location = new() { Site = i.Location.Site, FullAddress = i.Location.FullAddress }, Reporter = new() { Name = i.IsAnonymous ? "Anonymous" : i.ReporterName, IsAnonymous = i.IsAnonymous }, CreatedAt = i.CreatedAt };
}

public class DeleteIncidentCommandHandler : IRequestHandler<DeleteIncidentCommand, bool>
{
    private readonly IIncidentRepository _repo;
    public DeleteIncidentCommandHandler(IIncidentRepository repo) => _repo = repo;
    public async Task<bool> Handle(DeleteIncidentCommand request, CancellationToken ct)
    {
        var incident = await _repo.GetByIdAsync(request.Id, ct) ?? throw new DomainException("Incident not found.");
        if (incident.Status != IncidentStatus.Draft) throw new DomainException("Can only delete draft incidents.");
        await _repo.DeleteAsync(incident, ct);
        return true;
    }
}
