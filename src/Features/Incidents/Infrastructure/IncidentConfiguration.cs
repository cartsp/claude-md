using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NearMiss.Reporting.Features.Incidents.Domain;

namespace NearMiss.Reporting.Features.Incidents.Infrastructure;

public class IncidentConfiguration : IEntityTypeConfiguration<Incident>
{
    public void Configure(EntityTypeBuilder<Incident> builder)
    {
        builder.ToTable("incidents");
        builder.HasKey(i => i.Id);

        builder.Property(i => i.ReferenceNumber).IsRequired().HasMaxLength(50);
        builder.HasIndex(i => i.ReferenceNumber).IsUnique();
        builder.Property(i => i.Title).IsRequired().HasMaxLength(200);
        builder.Property(i => i.Description).IsRequired().HasMaxLength(5000);
        builder.Property(i => i.CategoryId).IsRequired();
        builder.Property(i => i.Severity).HasConversion<string>().IsRequired();
        builder.Property(i => i.Status).HasConversion<string>().IsRequired();
        builder.Property(i => i.IncidentDateTime).IsRequired();
        builder.Property(i => i.ReportedDateTime).IsRequired();

        builder.Property(i => i.ReporterName).HasMaxLength(200);
        builder.Property(i => i.ReporterEmail).HasMaxLength(256);
        builder.Property(i => i.ReporterPhone).HasMaxLength(50);
        builder.Property(i => i.ReporterDepartment).HasMaxLength(200);
        builder.Property(i => i.IsAnonymous).IsRequired();

        builder.Property(i => i.ImmediateActionsTaken).HasMaxLength(2000);
        builder.Property(i => i.RootCause).HasMaxLength(2000);
        builder.Property(i => i.RootCauseCategory).HasMaxLength(100);
        builder.Property(i => i.ResolutionNotes).HasMaxLength(2000);

        builder.Property(i => i.AssignedToName).HasMaxLength(200);
        builder.Property(i => i.ReviewedBy).HasMaxLength(200);

        builder.Property(i => i.CreatedAt).IsRequired();
        builder.Property(i => i.UpdatedAt);

        builder.OwnsOne(i => i.Location, locationBuilder =>
        {
            locationBuilder.Property(l => l.Site).IsRequired().HasMaxLength(200).HasColumnName("Location_Site");
            locationBuilder.Property(l => l.Area).HasMaxLength(200).HasColumnName("Location_Area");
            locationBuilder.Property(l => l.SpecificLocation).HasMaxLength(300).HasColumnName("Location_SpecificLocation");
            locationBuilder.Property(l => l.Latitude).HasColumnName("Location_Latitude");
            locationBuilder.Property(l => l.Longitude).HasColumnName("Location_Longitude");
            locationBuilder.Property(l => l.Address).HasMaxLength(500).HasColumnName("Location_Address");
            locationBuilder.Property(l => l.Postcode).HasMaxLength(20).HasColumnName("Location_Postcode");
        });

        builder.OwnsMany(i => i.Photos, photoBuilder =>
        {
            photoBuilder.ToTable("incident_photos");
            photoBuilder.WithOwner().HasForeignKey("IncidentId");
            photoBuilder.Property<Guid>("Id").ValueGeneratedOnAdd();
            photoBuilder.HasKey("Id");
            photoBuilder.Property(p => p.FileName).IsRequired().HasMaxLength(255);
            photoBuilder.Property(p => p.FilePath).IsRequired().HasMaxLength(1000);
            photoBuilder.Property(p => p.ContentType).IsRequired().HasMaxLength(100);
        });

        builder.OwnsMany(i => i.Witnesses, witnessBuilder =>
        {
            witnessBuilder.ToTable("incident_witnesses");
            witnessBuilder.WithOwner().HasForeignKey("IncidentId");
            witnessBuilder.Property<Guid>("Id").ValueGeneratedOnAdd();
            witnessBuilder.HasKey("Id");
            witnessBuilder.Property(w => w.Name).IsRequired().HasMaxLength(200);
        });

        builder.OwnsMany(i => i.CorrectiveActions, actionBuilder =>
        {
            actionBuilder.ToTable("incident_corrective_actions");
            actionBuilder.WithOwner().HasForeignKey("IncidentId");
            actionBuilder.Property<Guid>("Id").ValueGeneratedOnAdd();
            actionBuilder.HasKey("Id");
            actionBuilder.Property(a => a.Description).IsRequired().HasMaxLength(1000);
        });

        builder.HasIndex(i => i.Status);
        builder.HasIndex(i => i.CategoryId);
        builder.HasIndex(i => i.Severity);
        builder.HasIndex(i => i.IncidentDateTime);
    }
}
