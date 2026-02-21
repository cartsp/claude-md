using MapsterMapper;
using MediatR;
using NearMiss.Reporting.Features.Categories.Domain;
using NearMiss.Reporting.Features.Categories.DTOs;
using NearMiss.Reporting.Features.Incidents.Domain;
using NearMiss.Reporting.Shared.Domain;

namespace NearMiss.Reporting.Features.Categories.Commands;

public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand, CategoryResponse>
{
    private readonly ICategoryRepository _repo;
    public CreateCategoryCommandHandler(ICategoryRepository repo) => _repo = repo;
    public async Task<CategoryResponse> Handle(CreateCategoryCommand request, CancellationToken ct)
    {
        var cat = new IncidentCategory(request.Name, request.Description, request.Color, request.Icon, request.DisplayOrder);
        await _repo.AddAsync(cat, ct);
        return new() { Id = cat.Id, Name = cat.Name, Description = cat.Description, Color = cat.Color, Icon = cat.Icon, DisplayOrder = cat.DisplayOrder, IsActive = cat.IsActive };
    }
}

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, bool>
{
    private readonly ICategoryRepository _repo;
    private readonly IIncidentRepository _incidentRepo;
    public DeleteCategoryCommandHandler(ICategoryRepository repo, IIncidentRepository incidentRepo) { _repo = repo; _incidentRepo = incidentRepo; }
    public async Task<bool> Handle(DeleteCategoryCommand request, CancellationToken ct)
    {
        var cat = await _repo.GetByIdAsync(request.Id, ct) ?? throw new DomainException("Category not found.");
        var count = await _incidentRepo.GetCountByCategoryAsync(request.Id, ct);
        if (count > 0) throw new DomainException("Cannot delete category with incidents.");
        await _repo.DeleteAsync(cat, ct);
        return true;
    }
}
