namespace NearMiss.Reporting.Features.Categories.Domain;

public interface ICategoryRepository
{
    Task<IncidentCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<IncidentCategory>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<IncidentCategory>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task AddAsync(IncidentCategory category, CancellationToken cancellationToken = default);
    Task UpdateAsync(IncidentCategory category, CancellationToken cancellationToken = default);
    Task DeleteAsync(IncidentCategory category, CancellationToken cancellationToken = default);
}
