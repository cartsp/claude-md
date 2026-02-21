using Mapster;
using NearMiss.Reporting.Features.Incidents.Domain;
using NearMiss.Reporting.Features.Incidents.DTOs;

namespace NearMiss.Reporting.Features.Incidents.Mappings;

public static class IncidentMappings
{
    public static void Configure()
    {
        TypeAdapterConfig<Incident, IncidentResponse>
            .NewConfig()
            .Map(dest => dest.SeverityLabel, src => src.Severity.ToString())
            .Map(dest => dest.StatusLabel, src => src.Status.ToString())
            .Map(dest => dest.CategoryName, src => (string?)null)
            .Map(dest => dest.CategoryColor, src => (string?)null)
            .Map(dest => dest.Location, src => new LocationResponse
            {
                Site = src.Location.Site,
                Area = src.Location.Area,
                SpecificLocation = src.Location.SpecificLocation,
                Latitude = src.Location.Latitude,
                Longitude = src.Location.Longitude,
                FullAddress = src.Location.FullAddress,
                HasCoordinates = src.Location.HasCoordinates
            })
            .Map(dest => dest.Reporter, src => src.IsAnonymous
                ? new ReporterResponse { IsAnonymous = true, Name = "Anonymous" }
                : new ReporterResponse
                {
                    Id = src.ReporterId,
                    Name = src.ReporterName,
                    Email = src.ReporterEmail,
                    Department = src.ReporterDepartment,
                    IsAnonymous = false
                })
            .Map(dest => dest.Photos, src => src.Photos.Select(p => new PhotoResponse
            {
                Id = p.Id,
                FileName = p.FileName,
                Url = $"/api/incidents/{src.Id}/photos/{p.Id}",
                Caption = p.Caption,
                UploadedAt = p.UploadedAt
            }).ToList())
            .Map(dest => dest.Witnesses, src => src.Witnesses.Select(w => new WitnessResponse
            {
                Id = w.Id,
                Name = w.Name,
                Department = w.Department,
                Statement = w.Statement
            }).ToList())
            .Map(dest => dest.CorrectiveActions, src => src.CorrectiveActions.Select(ca => new CorrectiveActionResponse
            {
                Id = ca.Id,
                Description = ca.Description,
                AssignedTo = ca.AssignedTo,
                DueDate = ca.DueDate,
                IsCompleted = ca.IsCompleted
            }).ToList());
    }
}
