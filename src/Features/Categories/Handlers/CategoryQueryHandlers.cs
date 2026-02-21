using MediatR;
using NearMiss.Reporting.Features.Categories.Domain;
using NearMiss.Reporting.Features.Categories.DTOs;
using NearMiss.Reporting.Features.Incidents.Domain;

namespace NearMiss.Reporting.Features.Categories.Queries;

public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, List<CategoryResponse>>
{
    private readonly ICategoryRepository _repo;
    private readonly IIncidentRepository _incidentRepo;
    public GetAllCategoriesQueryHandler(ICategoryRepository repo, IIncidentRepository incidentRepo) { _repo = repo; _incidentRepo = incidentRepo; }
    public async Task<List<CategoryResponse>> Handle(GetAllCategoriesQuery request, CancellationToken ct)
    {
        var cats = await _repo.GetAllAsync(ct);
        var counts = await _incidentRepo.GetCountsByCategoryAsync(ct);
        return cats.Select(c => new CategoryResponse { Id = c.Id, Name = c.Name, Description = c.Description, Color = c.Color, Icon = c.Icon, DisplayOrder = c.DisplayOrder, IsActive = c.IsActive, IncidentCount = counts.GetValueOrDefault(c.Id) }).ToList();
    }
}

public class GetActiveCategoriesQueryHandler : IRequestHandler<GetActiveCategoriesQuery, List<CategoryResponse>>
{
    private readonly ICategoryRepository _repo;
    private readonly IIncidentRepository _incidentRepo;
    public GetActiveCategoriesQueryHandler(ICategoryRepository repo, IIncidentRepository incidentRepo) { _repo = repo; _incidentRepo = incidentRepo; }
    public async Task<List<CategoryResponse>> Handle(GetActiveCategoriesQuery request, CancellationToken ct)
    {
        var cats = await _repo.GetActiveAsync(ct);
        var counts = await _incidentRepo.GetCountsByCategoryAsync(ct);
        return cats.Select(c => new CategoryResponse { Id = c.Id, Name = c.Name, Description = c.Description, Color = c.Color, Icon = c.Icon, DisplayOrder = c.DisplayOrder, IsActive = c.IsActive, IncidentCount = counts.GetValueOrDefault(c.Id) }).ToList();
    }
}

public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, CategoryResponse?>
{
    private readonly ICategoryRepository _repo;
    private readonly IIncidentRepository _incidentRepo;
    public GetCategoryByIdQueryHandler(ICategoryRepository repo, IIncidentRepository incidentRepo) { _repo = repo; _incidentRepo = incidentRepo; }
    public async Task<CategoryResponse?> Handle(GetCategoryByIdQuery request, CancellationToken ct)
    {
        var cat = await _repo.GetByIdAsync(request.Id, ct);
        if (cat is null) return null;
        var count = await _incidentRepo.GetCountByCategoryAsync(request.Id, ct);
        return new CategoryResponse { Id = cat.Id, Name = cat.Name, Description = cat.Description, Color = cat.Color, Icon = cat.Icon, DisplayOrder = cat.DisplayOrder, IsActive = cat.IsActive, IncidentCount = count };
    }
}
