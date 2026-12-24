namespace SurveyManagement.Application.DTOs.OrganizationRegistration;

public class CreateOrganizationRegistrationRequest
{
    public string OrganizationName { get; set; } = string.Empty;

    public string RequestedSlug { get; set; } = string.Empty;

    public string AdminFullName { get; set; } = string.Empty;

    public string AdminEmail { get; set; } = string.Empty;

    public string? ContactPhone { get; set; }
}
