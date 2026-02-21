using NearMiss.Reporting.Features.Incidents.Events;
using NearMiss.Reporting.Shared.Domain;

namespace NearMiss.Reporting.Features.Incidents.Domain;

public class Incident : AggregateRoot
{
    private readonly List<IncidentPhoto> _photos = [];
    private readonly List<Witness> _witnesses = [];
    private readonly List<CorrectiveAction> _correctiveActions = [];

    public string ReferenceNumber { get; private set; } = null!;
    public string Title { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public Guid CategoryId { get; private set; }
    public IncidentSeverity Severity { get; private set; }
    public IncidentStatus Status { get; private set; }
    public DateTime IncidentDateTime { get; private set; }
    public DateTime ReportedDateTime { get; private set; }
    public IncidentLocation Location { get; private set; } = null!;

    public Guid? ReporterId { get; private set; }
    public string? ReporterName { get; private set; }
    public string? ReporterEmail { get; private set; }
    public string? ReporterPhone { get; private set; }
    public string? ReporterDepartment { get; private set; }
    public bool IsAnonymous { get; private set; }

    public string? ImmediateActionsTaken { get; private set; }
    public string? RootCause { get; private set; }
    public string? RootCauseCategory { get; private set; }
    public string? ResolutionNotes { get; private set; }

    public Guid? AssignedToId { get; private set; }
    public string? AssignedToName { get; private set; }
    public DateTime? ReviewedAt { get; private set; }
    public string? ReviewedBy { get; private set; }
    public DateTime? ResolvedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }

    public IReadOnlyCollection<IncidentPhoto> Photos => _photos.AsReadOnly();
    public IReadOnlyCollection<Witness> Witnesses => _witnesses.AsReadOnly();
    public IReadOnlyCollection<CorrectiveAction> CorrectiveActions => _correctiveActions.AsReadOnly();

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    private Incident() { }
#pragma warning restore CS8618

    public static Incident Create(
        string title,
        string description,
        Guid categoryId,
        IncidentSeverity severity,
        DateTime incidentDateTime,
        IncidentLocation location,
        Guid? reporterId = null,
        string? reporterName = null,
        string? reporterEmail = null,
        string? reporterPhone = null,
        string? reporterDepartment = null,
        bool isAnonymous = false,
        string? immediateActionsTaken = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required.");
        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("Description is required.");
        if (categoryId == Guid.Empty)
            throw new DomainException("Category is required.");
        if (location == null)
            throw new DomainException("Location is required.");

        var incident = new Incident
        {
            ReferenceNumber = GenerateReferenceNumber(),
            Title = title.Trim(),
            Description = description.Trim(),
            CategoryId = categoryId,
            Severity = severity,
            Status = IncidentStatus.Draft,
            IncidentDateTime = incidentDateTime,
            ReportedDateTime = DateTime.UtcNow,
            Location = location,
            ReporterId = reporterId,
            ReporterName = reporterName?.Trim(),
            ReporterEmail = reporterEmail?.Trim(),
            ReporterPhone = reporterPhone?.Trim(),
            ReporterDepartment = reporterDepartment?.Trim(),
            IsAnonymous = isAnonymous,
            ImmediateActionsTaken = immediateActionsTaken?.Trim()
        };

        incident.AddDomainEvent(new IncidentCreatedEvent(incident.Id, incident.ReferenceNumber));
        return incident;
    }

    private static string GenerateReferenceNumber()
    {
        var year = DateTime.UtcNow.Year;
        var month = DateTime.UtcNow.Month;
        var number = Random.Shared.Next(1, 1000000);
        return $"NM-{year}{month:D2}-{number:D6}";
    }

    public void Submit()
    {
        if (Status != IncidentStatus.Draft)
            throw new DomainException("Only draft incidents can be submitted.");

        var oldStatus = Status.ToString();
        Status = IncidentStatus.Submitted;
        SetUpdated();
        AddDomainEvent(new IncidentStatusChangedEvent(Id, oldStatus, Status.ToString()));
        AddDomainEvent(new IncidentSubmittedEvent(Id, ReferenceNumber));
    }

    public void StartReview(string reviewedBy)
    {
        if (Status != IncidentStatus.Submitted)
            throw new DomainException("Only submitted incidents can be reviewed.");

        var oldStatus = Status.ToString();
        Status = IncidentStatus.UnderReview;
        ReviewedAt = DateTime.UtcNow;
        ReviewedBy = reviewedBy;
        SetUpdated();
        AddDomainEvent(new IncidentStatusChangedEvent(Id, oldStatus, Status.ToString()));
    }

    public void StartInvestigation(Guid assignedToId, string assignedToName)
    {
        if (Status != IncidentStatus.UnderReview && Status != IncidentStatus.InformationRequested)
            throw new DomainException("Investigation can only start after initial review.");

        var oldStatus = Status.ToString();
        Status = IncidentStatus.Investigation;
        AssignedToId = assignedToId;
        AssignedToName = assignedToName;
        SetUpdated();
        AddDomainEvent(new IncidentStatusChangedEvent(Id, oldStatus, Status.ToString()));
    }

    public void SetRootCause(string rootCause, string? rootCauseCategory = null)
    {
        if (Status != IncidentStatus.Investigation)
            throw new DomainException("Root cause can only be set during investigation.");

        if (string.IsNullOrWhiteSpace(rootCause))
            throw new DomainException("Root cause description is required.");

        RootCause = rootCause.Trim();
        RootCauseCategory = rootCauseCategory?.Trim();
        SetUpdated();
    }

    public void Resolve(string resolutionNotes)
    {
        if (Status != IncidentStatus.Investigation)
            throw new DomainException("Can only resolve incidents under investigation.");

        if (string.IsNullOrWhiteSpace(resolutionNotes))
            throw new DomainException("Resolution notes are required.");

        var oldStatus = Status.ToString();
        Status = IncidentStatus.Resolved;
        ResolutionNotes = resolutionNotes.Trim();
        ResolvedAt = DateTime.UtcNow;
        SetUpdated();
        AddDomainEvent(new IncidentStatusChangedEvent(Id, oldStatus, Status.ToString()));
        AddDomainEvent(new IncidentResolvedEvent(Id, ResolutionNotes, ResolvedAt.Value));
    }

    public void Close()
    {
        if (Status != IncidentStatus.Resolved)
            throw new DomainException("Only resolved incidents can be closed.");

        var oldStatus = Status.ToString();
        Status = IncidentStatus.Closed;
        ClosedAt = DateTime.UtcNow;
        SetUpdated();
        AddDomainEvent(new IncidentStatusChangedEvent(Id, oldStatus, Status.ToString()));
    }

    public void UpdateSeverity(IncidentSeverity severity)
    {
        Severity = severity;
        SetUpdated();
    }

    public void UpdateCategory(Guid categoryId)
    {
        if (categoryId == Guid.Empty)
            throw new DomainException("Category is required.");
        CategoryId = categoryId;
        SetUpdated();
    }

    public void UpdateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required.");
        Title = title.Trim();
        SetUpdated();
    }

    public void UpdateDescription(string description)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("Description is required.");
        Description = description.Trim();
        SetUpdated();
    }

    public void UpdateLocation(IncidentLocation location)
    {
        Location = location ?? throw new DomainException("Location is required.");
        SetUpdated();
    }

    public void UpdateIncidentDateTime(DateTime incidentDateTime)
    {
        if (incidentDateTime > DateTime.UtcNow)
            throw new DomainException("Incident date cannot be in the future.");
        IncidentDateTime = incidentDateTime;
        SetUpdated();
    }

    public IncidentPhoto AddPhoto(string fileName, string filePath, string contentType, long fileSizeBytes, string? caption = null)
    {
        if (_photos.Count >= 10)
            throw new DomainException("Maximum 10 photos allowed per incident.");

        var photo = new IncidentPhoto(Id, fileName, filePath, contentType, fileSizeBytes, caption, _photos.Count);
        _photos.Add(photo);
        SetUpdated();
        AddDomainEvent(new IncidentPhotoAddedEvent(Id, photo.Id, fileName));
        return photo;
    }

    public Witness AddWitness(string name, string? email = null, string? phone = null, string? department = null, string? statement = null)
    {
        var witness = new Witness(Id, name, email, phone, department, statement);
        _witnesses.Add(witness);
        SetUpdated();
        return witness;
    }

    public CorrectiveAction AddCorrectiveAction(string description, string? assignedTo = null, DateTime? dueDate = null, int priority = 1)
    {
        var action = new CorrectiveAction(Id, description, assignedTo, dueDate, priority);
        _correctiveActions.Add(action);
        SetUpdated();
        return action;
    }
}
