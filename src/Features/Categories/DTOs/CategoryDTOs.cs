namespace NearMiss.Reporting.Features.Categories.DTOs;

public record CreateCategoryRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Color { get; init; } = "#3B82F6";
    public string? Icon { get; init; }
    public int DisplayOrder { get; init; }
}

public record UpdateCategoryRequest
{
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Color { get; init; } = "#3B82F6";
    public string? Icon { get; init; }
    public int DisplayOrder { get; init; }
}

public record CategoryResponse
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Color { get; init; } = string.Empty;
    public string? Icon { get; init; }
    public int DisplayOrder { get; init; }
    public bool IsActive { get; init; }
    public int IncidentCount { get; init; }
}
