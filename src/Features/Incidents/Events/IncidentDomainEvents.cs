using NearMiss.Reporting.Shared.Domain;

namespace NearMiss.Reporting.Features.Incidents.Events;

public record IncidentCreatedEvent(Guid IncidentId, string ReferenceNumber) : IDomainEvent;
public record IncidentStatusChangedEvent(Guid IncidentId, string OldStatus, string NewStatus) : IDomainEvent;
public record IncidentSubmittedEvent(Guid IncidentId, string ReferenceNumber) : IDomainEvent;
public record IncidentPhotoAddedEvent(Guid IncidentId, Guid PhotoId, string FileName) : IDomainEvent;
public record IncidentResolvedEvent(Guid IncidentId, string Resolution, DateTime ResolvedAt) : IDomainEvent;
