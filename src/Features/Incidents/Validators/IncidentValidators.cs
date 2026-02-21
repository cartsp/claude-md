using FluentValidation;
using NearMiss.Reporting.Features.Incidents.DTOs;

namespace NearMiss.Reporting.Features.Incidents.Validators;

public class CreateIncidentRequestValidator : AbstractValidator<CreateIncidentRequest>
{
    public CreateIncidentRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(5000);
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.IncidentDateTime).NotEmpty().LessThanOrEqualTo(DateTime.UtcNow);
        RuleFor(x => x.Location).NotNull().SetValidator(new LocationRequestValidator());
        RuleFor(x => x.ReporterEmail).EmailAddress().When(x => !string.IsNullOrEmpty(x.ReporterEmail));
        RuleFor(x => x.ReporterName).NotEmpty().When(x => !x.IsAnonymous && !x.ReporterId.HasValue);
    }
}

public class LocationRequestValidator : AbstractValidator<LocationRequest>
{
    public LocationRequestValidator()
    {
        RuleFor(x => x.Site).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90).When(x => x.Latitude.HasValue);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180).When(x => x.Longitude.HasValue);
    }
}
