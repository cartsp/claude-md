namespace NearMiss.Reporting.Features.Incidents.Domain;

public class Witness
{
    public Guid Id { get; private set; }
    public Guid IncidentId { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? Department { get; private set; }
    public string? Statement { get; private set; }
    public DateTime CreatedAt { get; private set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    private Witness() { }
#pragma warning restore CS8618

    public Witness(
        Guid incidentId,
        string name,
        string? email = null,
        string? phone = null,
        string? department = null,
        string? statement = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Witness name is required.", nameof(name));

        Id = Guid.NewGuid();
        IncidentId = incidentId;
        Name = name;
        Email = email;
        Phone = phone;
        Department = department;
        Statement = statement;
        CreatedAt = DateTime.UtcNow;
    }
}
