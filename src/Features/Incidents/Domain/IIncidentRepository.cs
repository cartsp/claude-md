namespace NearMiss.Reporting.Features.Incidents.Domain;

public interface IIncidentRepository
{
    Task<Incident?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Incident?> GetByReferenceNumberAsync(string referenceNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Incident>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Incident>> GetByStatusAsync(IncidentStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Incident>> GetByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Incident>> GetByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Incident>> GetRecentAsync(int count, CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);
    Task<int> GetCountByCategoryAsync(Guid categoryId, CancellationToken cancellationToken = default);
    Task<int> GetCountByDateRangeAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<Dictionary<IncidentStatus, int>> GetCountsByStatusAsync(CancellationToken cancellationToken = default);
    Task<Dictionary<Guid, int>> GetCountsByCategoryAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Incident incident, CancellationToken cancellationToken = default);
    Task UpdateAsync(Incident incident, CancellationToken cancellationToken = default);
    Task DeleteAsync(Incident incident, CancellationToken cancellationToken = default);
}
