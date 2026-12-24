using SurveyManagement.Domain.Enums;

namespace SurveyManagement.Domain.Entities;

public class OrganizationRegistrationRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string OrganizationName { get; set; } = string.Empty;

    public string RequestedSlug { get; set; } = string.Empty;

    public string AdminFullName { get; set; } = string.Empty;

    public string AdminEmail { get; set; } = string.Empty;

    public string? ContactPhone { get; set; }

    public RegistrationRequestStatus Status { get; set; }
        = RegistrationRequestStatus.Pending;

    public DateTime SubmittedAtUtc { get; set; }
        = DateTime.UtcNow;

    public DateTime? ReviewedAtUtc { get; set; }

    public string? ReviewNotes { get; set; }
}
