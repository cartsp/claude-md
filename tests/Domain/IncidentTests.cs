using FluentAssertions;
using NearMiss.Reporting.Features.Incidents.Domain;
using NearMiss.Reporting.Shared.Domain;
using Xunit;

namespace NearMiss.Reporting.Tests.Domain;

public class IncidentTests
{
    private readonly IncidentLocation _validLocation = new("Belfast Depot", "Main Building", "Area 5", 54.6, -6.0, null, null);
    private readonly Guid _validCategoryId = Guid.NewGuid();

    [Fact]
    public void Create_WithValidParameters_CreatesIncidentWithDraftStatus()
    {
        // Arrange
        var title = "Test Incident";
        var description = "This is a test incident description";
        var incidentDateTime = DateTime.UtcNow.AddHours(-2);

        // Act
        var incident = Incident.Create(
            title,
            description,
            _validCategoryId,
            IncidentSeverity.Medium,
            incidentDateTime,
            _validLocation);

        // Assert
        incident.Should().NotBeNull();
        incident.Title.Should().Be(title);
        incident.Description.Should().Be(description);
        incident.CategoryId.Should().Be(_validCategoryId);
        incident.Severity.Should().Be(IncidentSeverity.Medium);
        incident.Status.Should().Be(IncidentStatus.Draft);
        incident.IncidentDateTime.Should().Be(incidentDateTime);
        incident.Location.Should().Be(_validLocation);
        incident.ReferenceNumber.Should().StartWith("NM-");
        incident.ReportedDateTime.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_WithMissingTitle_ThrowsDomainException()
    {
        // Arrange
        var action = () => Incident.Create(
            "",
            "Description",
            _validCategoryId,
            IncidentSeverity.Low,
            DateTime.UtcNow.AddHours(-1),
            _validLocation);

        // Act & Assert
        action.Should().Throw<DomainException>()
            .WithMessage("Title is required.");
    }

    [Fact]
    public void Create_WithMissingDescription_ThrowsDomainException()
    {
        // Arrange
        var action = () => Incident.Create(
            "Title",
            "",
            _validCategoryId,
            IncidentSeverity.Low,
            DateTime.UtcNow.AddHours(-1),
            _validLocation);

        // Act & Assert
        action.Should().Throw<DomainException>()
            .WithMessage("Description is required.");
    }

    [Fact]
    public void Create_WithEmptyCategoryId_ThrowsDomainException()
    {
        // Arrange
        var action = () => Incident.Create(
            "Title",
            "Description",
            Guid.Empty,
            IncidentSeverity.Low,
            DateTime.UtcNow.AddHours(-1),
            _validLocation);

        // Act & Assert
        action.Should().Throw<DomainException>()
            .WithMessage("Category is required.");
    }

    [Fact]
    public void Create_WithNullLocation_ThrowsDomainException()
    {
        // Arrange
        var action = () => Incident.Create(
            "Title",
            "Description",
            _validCategoryId,
            IncidentSeverity.Low,
            DateTime.UtcNow.AddHours(-1),
            null!);

        // Act & Assert
        action.Should().Throw<DomainException>()
            .WithMessage("Location is required.");
    }

    [Fact]
    public void Submit_WhenDraft_ChangesStatusToSubmitted()
    {
        // Arrange
        var incident = CreateValidIncident();

        // Act
        incident.Submit();

        // Assert
        incident.Status.Should().Be(IncidentStatus.Submitted);
    }

    [Fact]
    public void Submit_WhenAlreadySubmitted_ThrowsDomainException()
    {
        // Arrange
        var incident = CreateValidIncident();
        incident.Submit();

        // Act
        var action = () => incident.Submit();

        // Assert
        action.Should().Throw<DomainException>()
            .WithMessage("Only draft incidents can be submitted.");
    }

    [Fact]
    public void StartReview_WhenSubmitted_ChangesStatusToUnderReview()
    {
        // Arrange
        var incident = CreateValidIncident();
        incident.Submit();

        // Act
        incident.StartReview("Safety Officer");

        // Assert
        incident.Status.Should().Be(IncidentStatus.UnderReview);
        incident.ReviewedBy.Should().Be("Safety Officer");
        incident.ReviewedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void StartReview_WhenNotSubmitted_ThrowsDomainException()
    {
        // Arrange
        var incident = CreateValidIncident();

        // Act
        var action = () => incident.StartReview("Safety Officer");

        // Assert
        action.Should().Throw<DomainException>()
            .WithMessage("Only submitted incidents can be reviewed.");
    }

    [Fact]
    public void StartInvestigation_AfterReview_ChangesStatusToInvestigation()
    {
        // Arrange
        var incident = CreateValidIncident();
        incident.Submit();
        incident.StartReview("Safety Officer");
        var assignedToId = Guid.NewGuid();

        // Act
        incident.StartInvestigation(assignedToId, "Investigator");

        // Assert
        incident.Status.Should().Be(IncidentStatus.Investigation);
        incident.AssignedToId.Should().Be(assignedToId);
        incident.AssignedToName.Should().Be("Investigator");
    }

    [Fact]
    public void StartInvestigation_WithoutReview_ThrowsDomainException()
    {
        // Arrange
        var incident = CreateValidIncident();

        // Act
        var action = () => incident.StartInvestigation(Guid.NewGuid(), "Investigator");

        // Assert
        action.Should().Throw<DomainException>()
            .WithMessage("Investigation can only start after initial review.");
    }

    [Fact]
    public void SetRootCause_DuringInvestigation_SetsRootCause()
    {
        // Arrange
        var incident = CreateValidIncident();
        incident.Submit();
        incident.StartReview("Safety Officer");
        incident.StartInvestigation(Guid.NewGuid(), "Investigator");

        // Act
        incident.SetRootCause("Equipment failure due to lack of maintenance", "Equipment");

        // Assert
        incident.RootCause.Should().Be("Equipment failure due to lack of maintenance");
        incident.RootCauseCategory.Should().Be("Equipment");
    }

    [Fact]
    public void SetRootCause_WhenNotInInvestigation_ThrowsDomainException()
    {
        // Arrange
        var incident = CreateValidIncident();

        // Act
        var action = () => incident.SetRootCause("Root cause");

        // Assert
        action.Should().Throw<DomainException>()
            .WithMessage("Root cause can only be set during investigation.");
    }

    [Fact]
    public void Resolve_AfterInvestigationWithRootCause_ChangesStatusToResolved()
    {
        // Arrange
        var incident = CreateValidIncident();
        incident.Submit();
        incident.StartReview("Safety Officer");
        incident.StartInvestigation(Guid.NewGuid(), "Investigator");
        incident.SetRootCause("Root cause");

        // Act
        incident.Resolve("Corrective actions implemented");

        // Assert
        incident.Status.Should().Be(IncidentStatus.Resolved);
        incident.ResolutionNotes.Should().Be("Corrective actions implemented");
        incident.ResolvedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Resolve_WithoutRootCause_StillResolves()
    {
        // Arrange
        var incident = CreateValidIncident();
        incident.Submit();
        incident.StartReview("Safety Officer");
        incident.StartInvestigation(Guid.NewGuid(), "Investigator");

        // Act
        incident.Resolve("Corrective actions implemented");

        // Assert
        incident.Status.Should().Be(IncidentStatus.Resolved);
    }

    [Fact]
    public void Close_WhenResolved_ChangesStatusToClosed()
    {
        // Arrange
        var incident = CreateValidIncident();
        incident.Submit();
        incident.StartReview("Safety Officer");
        incident.StartInvestigation(Guid.NewGuid(), "Investigator");
        incident.Resolve("Resolved");

        // Act
        incident.Close();

        // Assert
        incident.Status.Should().Be(IncidentStatus.Closed);
        incident.ClosedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Close_WhenNotResolved_ThrowsDomainException()
    {
        // Arrange
        var incident = CreateValidIncident();

        // Act
        var action = () => incident.Close();

        // Assert
        action.Should().Throw<DomainException>()
            .WithMessage("Only resolved incidents can be closed.");
    }

    [Fact]
    public void AddPhoto_WhenValid_AddsPhotoToList()
    {
        // Arrange
        var incident = CreateValidIncident();

        // Act
        var photo = incident.AddPhoto("photo.jpg", "/photos/photo.jpg", "image/jpeg", 1024, "Test photo");

        // Assert
        incident.Photos.Should().HaveCount(1);
        incident.Photos.First().Should().Be(photo);
        photo.FileName.Should().Be("photo.jpg");
        photo.Caption.Should().Be("Test photo");
    }

    [Fact]
    public void AddPhoto_WhenMaxPhotosReached_ThrowsDomainException()
    {
        // Arrange
        var incident = CreateValidIncident();
        for (int i = 0; i < 10; i++)
        {
            incident.AddPhoto($"photo{i}.jpg", $"/photos/photo{i}.jpg", "image/jpeg", 1024);
        }

        // Act
        var action = () => incident.AddPhoto("photo11.jpg", "/photos/photo11.jpg", "image/jpeg", 1024);

        // Assert
        action.Should().Throw<DomainException>()
            .WithMessage("Maximum 10 photos allowed per incident.");
    }

    [Fact]
    public void AddWitness_WhenValid_AddsWitnessToList()
    {
        // Arrange
        var incident = CreateValidIncident();

        // Act
        var witness = incident.AddWitness("John Doe", "john@example.com", null, "Operations", "Saw the incident");

        // Assert
        incident.Witnesses.Should().HaveCount(1);
        incident.Witnesses.First().Should().Be(witness);
        witness.Name.Should().Be("John Doe");
        witness.Statement.Should().Be("Saw the incident");
    }

    [Fact]
    public void AddCorrectiveAction_WhenValid_AddsActionToList()
    {
        // Arrange
        var incident = CreateValidIncident();

        // Act
        var action = incident.AddCorrectiveAction("Install safety guard", "Maintenance Team", DateTime.UtcNow.AddDays(7));

        // Assert
        incident.CorrectiveActions.Should().HaveCount(1);
        incident.CorrectiveActions.First().Should().Be(action);
        action.Description.Should().Be("Install safety guard");
        action.AssignedTo.Should().Be("Maintenance Team");
    }

    [Fact]
    public void UpdateSeverity_ChangesSeverity()
    {
        // Arrange
        var incident = CreateValidIncident();
        incident.Severity.Should().Be(IncidentSeverity.Medium);

        // Act
        incident.UpdateSeverity(IncidentSeverity.High);

        // Assert
        incident.Severity.Should().Be(IncidentSeverity.High);
    }

    [Fact]
    public void UpdateCategory_WithValidCategoryId_ChangesCategory()
    {
        // Arrange
        var incident = CreateValidIncident();
        var newCategoryId = Guid.NewGuid();

        // Act
        incident.UpdateCategory(newCategoryId);

        // Assert
        incident.CategoryId.Should().Be(newCategoryId);
    }

    [Fact]
    public void UpdateCategory_WithEmptyCategoryId_ThrowsDomainException()
    {
        // Arrange
        var incident = CreateValidIncident();

        // Act
        var action = () => incident.UpdateCategory(Guid.Empty);

        // Assert
        action.Should().Throw<DomainException>()
            .WithMessage("Category is required.");
    }

    [Fact]
    public void UpdateTitle_WhenValid_UpdatesTitle()
    {
        // Arrange
        var incident = CreateValidIncident();
        var newTitle = "Updated Title";

        // Act
        incident.UpdateTitle(newTitle);

        // Assert
        incident.Title.Should().Be(newTitle);
    }

    [Fact]
    public void UpdateTitle_WhenEmpty_ThrowsDomainException()
    {
        // Arrange
        var incident = CreateValidIncident();

        // Act
        var action = () => incident.UpdateTitle("");

        // Assert
        action.Should().Throw<DomainException>()
            .WithMessage("Title is required.");
    }

    [Fact]
    public void UpdateDescription_WhenValid_UpdatesDescription()
    {
        // Arrange
        var incident = CreateValidIncident();
        var newDescription = "Updated description with more details";

        // Act
        incident.UpdateDescription(newDescription);

        // Assert
        incident.Description.Should().Be(newDescription);
    }

    [Fact]
    public void UpdateDescription_WhenEmpty_ThrowsDomainException()
    {
        // Arrange
        var incident = CreateValidIncident();

        // Act
        var action = () => incident.UpdateDescription("");

        // Assert
        action.Should().Throw<DomainException>()
            .WithMessage("Description is required.");
    }

    [Fact]
    public void UpdateIncidentDateTime_WithFutureDate_ThrowsDomainException()
    {
        // Arrange
        var incident = CreateValidIncident();

        // Act
        var action = () => incident.UpdateIncidentDateTime(DateTime.UtcNow.AddDays(1));

        // Assert
        action.Should().Throw<DomainException>()
            .WithMessage("Incident date cannot be in the future.");
    }

    [Fact]
    public void Create_WithReporterInformation_SetsReporterFields()
    {
        // Arrange
        var reporterId = Guid.NewGuid();
        var reporterName = "John Reporter";
        var reporterEmail = "john@company.com";
        var reporterDepartment = "Operations";

        // Act
        var incident = Incident.Create(
            "Title",
            "Description",
            _validCategoryId,
            IncidentSeverity.Medium,
            DateTime.UtcNow.AddHours(-1),
            _validLocation,
            reporterId,
            reporterName,
            reporterEmail,
            null,
            reporterDepartment,
            false,
            "Immediate action taken");

        // Assert
        incident.ReporterId.Should().Be(reporterId);
        incident.ReporterName.Should().Be(reporterName);
        incident.ReporterEmail.Should().Be(reporterEmail);
        incident.ReporterDepartment.Should().Be(reporterDepartment);
        incident.IsAnonymous.Should().BeFalse();
        incident.ImmediateActionsTaken.Should().Be("Immediate action taken");
    }

    [Fact]
    public void Create_WhenAnonymous_SetsIsAnonymousTrue()
    {
        // Act
        var incident = Incident.Create(
            "Title",
            "Description",
            _validCategoryId,
            IncidentSeverity.Medium,
            DateTime.UtcNow.AddHours(-1),
            _validLocation,
            isAnonymous: true);

        // Assert
        incident.IsAnonymous.Should().BeTrue();
    }

    private Incident CreateValidIncident()
    {
        return Incident.Create(
            "Test Incident",
            "Test Description",
            _validCategoryId,
            IncidentSeverity.Medium,
            DateTime.UtcNow.AddHours(-1),
            _validLocation);
    }
}
