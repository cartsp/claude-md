using MediatR;
using NearMiss.Reporting.Features.Categories.DTOs;

namespace NearMiss.Reporting.Features.Categories.Queries;

public record GetCategoryByIdQuery : IRequest<CategoryResponse?> { public Guid Id { get; init; } }
public record GetAllCategoriesQuery : IRequest<List<CategoryResponse>>;
public record GetActiveCategoriesQuery : IRequest<List<CategoryResponse>>;
