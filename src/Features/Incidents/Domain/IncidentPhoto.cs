namespace NearMiss.Reporting.Features.Incidents.Domain;

public class IncidentPhoto
{
    public Guid Id { get; private set; }
    public Guid IncidentId { get; private set; }
    public string FileName { get; private set; } = null!;
    public string FilePath { get; private set; } = null!;
    public string ContentType { get; private set; } = null!;
    public long FileSizeBytes { get; private set; }
    public string? Caption { get; private set; }
    public DateTime UploadedAt { get; private set; }
    public int DisplayOrder { get; private set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    private IncidentPhoto() { }
#pragma warning restore CS8618

    public IncidentPhoto(
        Guid incidentId,
        string fileName,
        string filePath,
        string contentType,
        long fileSizeBytes,
        string? caption = null,
        int displayOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("File name is required.", nameof(fileName));
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("File path is required.", nameof(filePath));
        if (string.IsNullOrWhiteSpace(contentType))
            throw new ArgumentException("Content type is required.", nameof(contentType));
        if (!contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Only image files are allowed.", nameof(contentType));
        if (fileSizeBytes <= 0)
            throw new ArgumentException("File size must be positive.", nameof(fileSizeBytes));
        if (fileSizeBytes > 10 * 1024 * 1024)
            throw new ArgumentException("File size cannot exceed 10MB.", nameof(fileSizeBytes));

        Id = Guid.NewGuid();
        IncidentId = incidentId;
        FileName = fileName;
        FilePath = filePath;
        ContentType = contentType;
        FileSizeBytes = fileSizeBytes;
        Caption = caption;
        DisplayOrder = displayOrder;
        UploadedAt = DateTime.UtcNow;
    }
}
