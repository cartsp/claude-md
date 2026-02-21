namespace NearMiss.Reporting.Features.Incidents.Domain;

public enum IncidentStatus
{
    Draft = 0,
    Submitted = 1,
    UnderReview = 2,
    InformationRequested = 3,
    Investigation = 4,
    Resolved = 5,
    Closed = 6
}
