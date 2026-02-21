namespace NearMiss.Reporting.Features.Incidents.Domain;

public class IncidentLocation
{
    public string Site { get; private set; } = null!;
    public string? Area { get; private set; }
    public string? SpecificLocation { get; private set; }
    public double? Latitude { get; private set; }
    public double? Longitude { get; private set; }
    public string? Address { get; private set; }
    public string? Postcode { get; private set; }

#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    private IncidentLocation() { }
#pragma warning restore CS8618

    public IncidentLocation(
        string site,
        string? area = null,
        string? specificLocation = null,
        double? latitude = null,
        double? longitude = null,
        string? address = null,
        string? postcode = null)
    {
        if (string.IsNullOrWhiteSpace(site))
            throw new ArgumentException("Site is required.", nameof(site));

        Site = site;
        Area = area;
        SpecificLocation = specificLocation;
        Latitude = latitude;
        Longitude = longitude;
        Address = address;
        Postcode = postcode;
    }

    public string FullAddress
    {
        get
        {
            var parts = new List<string> { Site };
            if (!string.IsNullOrWhiteSpace(Area)) parts.Add(Area);
            if (!string.IsNullOrWhiteSpace(SpecificLocation)) parts.Add(SpecificLocation);
            if (!string.IsNullOrWhiteSpace(Address)) parts.Add(Address);
            if (!string.IsNullOrWhiteSpace(Postcode)) parts.Add(Postcode);
            return string.Join(", ", parts);
        }
    }

    public bool HasCoordinates => Latitude.HasValue && Longitude.HasValue;
}
