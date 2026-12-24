namespace SurveyManagement.Application.DTOs.OrganizationRegistration;

public class OrganizationRegistrationResponse
{
    public Guid Id { get; set; }

    public string OrganizationName { get; set; } = string.Empty;

    public string RequestedSlug { get; set; } = string.Empty;

    public string AdminEmail { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime SubmittedAtUtc { get; set; }
}
