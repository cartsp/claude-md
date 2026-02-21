using NearMiss.Reporting.Shared.Domain;

namespace NearMiss.Reporting.Features.Categories.Domain;

public class IncidentCategory : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string Description { get; private set; } = null!;
    public string Color { get; private set; } = null!;
    public string? Icon { get; private set; }
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    private IncidentCategory() { }
#pragma warning restore CS8618

    public IncidentCategory(string name, string description, string color, string? icon = null, int displayOrder = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Category name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Category description is required.", nameof(description));
        if (string.IsNullOrWhiteSpace(color))
            throw new ArgumentException("Category color is required.", nameof(color));

        Name = name.Trim();
        Description = description.Trim();
        Color = color.Trim();
        Icon = icon?.Trim();
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public void Update(string name, string description, string color, string? icon = null, int displayOrder = 0)
    {
        Name = name.Trim();
        Description = description.Trim();
        Color = color.Trim();
        Icon = icon?.Trim();
        DisplayOrder = displayOrder;
        SetUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        SetUpdated();
    }
}
