using Microsoft.EntityFrameworkCore;
using NearMiss.Reporting.Features.Incidents.Domain;
using NearMiss.Reporting.Shared.Infrastructure.Persistence;

namespace NearMiss.Reporting.Features.Incidents.Infrastructure;

public class IncidentRepository : IIncidentRepository
{
    private readonly AppDbContext _context;

    public IncidentRepository(AppDbContext context) => _context = context;

    public async Task<Incident?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await _context.Incidents.FirstOrDefaultAsync(i => i.Id == id, ct);

    public async Task<Incident?> GetByReferenceNumberAsync(string refNum, CancellationToken ct = default) =>
        await _context.Incidents.FirstOrDefaultAsync(i => i.ReferenceNumber == refNum, ct);

    public async Task<IReadOnlyList<Incident>> GetAllAsync(CancellationToken ct = default) =>
        await _context.Incidents.OrderByDescending(i => i.ReportedDateTime).ToListAsync(ct);

    public async Task<IReadOnlyList<Incident>> GetByStatusAsync(IncidentStatus status, CancellationToken ct = default) =>
        await _context.Incidents.Where(i => i.Status == status).OrderByDescending(i => i.ReportedDateTime).ToListAsync(ct);

    public async Task<IReadOnlyList<Incident>> GetByCategoryAsync(Guid categoryId, CancellationToken ct = default) =>
        await _context.Incidents.Where(i => i.CategoryId == categoryId).OrderByDescending(i => i.ReportedDateTime).ToListAsync(ct);

    public async Task<IReadOnlyList<Incident>> GetByDateRangeAsync(DateTime start, DateTime end, CancellationToken ct = default) =>
        await _context.Incidents.Where(i => i.IncidentDateTime >= start && i.IncidentDateTime <= end).OrderByDescending(i => i.IncidentDateTime).ToListAsync(ct);

    public async Task<IReadOnlyList<Incident>> GetRecentAsync(int count, CancellationToken ct = default) =>
        await _context.Incidents.OrderByDescending(i => i.ReportedDateTime).Take(count).ToListAsync(ct);

    public async Task<int> GetCountAsync(CancellationToken ct = default) =>
        await _context.Incidents.CountAsync(ct);

    public async Task<int> GetCountByCategoryAsync(Guid categoryId, CancellationToken ct = default) =>
        await _context.Incidents.Where(i => i.CategoryId == categoryId).CountAsync(ct);

    public async Task<int> GetCountByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken ct = default) =>
        await _context.Incidents.Where(i => i.IncidentDateTime >= startDate && i.IncidentDateTime <= endDate).CountAsync(ct);

    public async Task<Dictionary<IncidentStatus, int>> GetCountsByStatusAsync(CancellationToken ct = default) =>
        await _context.Incidents.GroupBy(i => i.Status).Select(g => new { Status = g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Status, x => x.Count, ct);

    public async Task<Dictionary<Guid, int>> GetCountsByCategoryAsync(CancellationToken ct = default) =>
        await _context.Incidents.GroupBy(i => i.CategoryId).Select(g => new { CategoryId = g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.CategoryId, x => x.Count, ct);

    public async Task AddAsync(Incident incident, CancellationToken ct = default)
    {
        await _context.Incidents.AddAsync(incident, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Incident incident, CancellationToken ct = default)
    {
        _context.Incidents.Update(incident);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Incident incident, CancellationToken ct = default)
    {
        _context.Incidents.Remove(incident);
        await _context.SaveChangesAsync(ct);
    }
}
