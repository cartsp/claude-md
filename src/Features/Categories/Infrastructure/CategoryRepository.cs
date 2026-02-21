using Microsoft.EntityFrameworkCore;
using NearMiss.Reporting.Features.Categories.Domain;
using NearMiss.Reporting.Shared.Infrastructure.Persistence;

namespace NearMiss.Reporting.Features.Categories.Infrastructure;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context) => _context = context;

    public async Task<IncidentCategory?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _context.Categories.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<IncidentCategory>> GetAllAsync(CancellationToken ct = default) =>
        await _context.Categories.OrderBy(c => c.DisplayOrder).ToListAsync(ct);

    public async Task<IReadOnlyList<IncidentCategory>> GetActiveAsync(CancellationToken ct = default) =>
        await _context.Categories.Where(c => c.IsActive).OrderBy(c => c.DisplayOrder).ToListAsync(ct);

    public async Task AddAsync(IncidentCategory category, CancellationToken ct = default)
    {
        await _context.Categories.AddAsync(category, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(IncidentCategory category, CancellationToken ct = default)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(IncidentCategory category, CancellationToken ct = default)
    {
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync(ct);
    }
}
