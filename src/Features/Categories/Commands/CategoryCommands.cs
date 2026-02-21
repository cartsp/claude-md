using MediatR;
using NearMiss.Reporting.Features.Categories.DTOs;

namespace NearMiss.Reporting.Features.Categories.Commands;

public record CreateCategoryCommand : IRequest<CategoryResponse> { public string Name { get; init; } = string.Empty; public string Description { get; init; } = string.Empty; public string Color { get; init; } = "#3B82F6"; public string? Icon { get; init; } public int DisplayOrder { get; init; } }
public record UpdateCategoryCommand : IRequest<CategoryResponse> { public Guid Id { get; init; } public string Name { get; init; } = string.Empty; public string Description { get; init; } = string.Empty; public string Color { get; init; } = "#3B82F6"; public string? Icon { get; init; } public int DisplayOrder { get; init; } }
public record DeleteCategoryCommand : IRequest<bool> { public Guid Id { get; init; } }
