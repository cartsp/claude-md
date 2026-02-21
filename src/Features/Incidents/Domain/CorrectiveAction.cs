namespace NearMiss.Reporting.Features.Incidents.Domain;

public class CorrectiveAction
{
    public Guid Id { get; private set; }
    public Guid IncidentId { get; private set; }
    public string Description { get; private set; } = null!;
    public string? AssignedTo { get; private set; }
    public DateTime? DueDate { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public bool IsCompleted { get; private set; }
    public int Priority { get; private set; }
    public DateTime CreatedAt { get; private set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    private CorrectiveAction() { }
#pragma warning restore CS8618

    public CorrectiveAction(
        Guid incidentId,
        string description,
        string? assignedTo = null,
        DateTime? dueDate = null,
        int priority = 1)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.", nameof(description));
        if (priority < 1 || priority > 5)
            throw new ArgumentException("Priority must be between 1 and 5.", nameof(priority));

        Id = Guid.NewGuid();
        IncidentId = incidentId;
        Description = description;
        AssignedTo = assignedTo;
        DueDate = dueDate;
        Priority = priority;
        IsCompleted = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkCompleted()
    {
        IsCompleted = true;
        CompletedAt = DateTime.UtcNow;
    }
}
