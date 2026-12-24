using SurveyManagement.Application.DTOs.OrganizationRegistration;

namespace SurveyManagement.Application.Interfaces;

public interface IOrganizationRegistrationService
{
    Task<OrganizationRegistrationResponse> RegisterAsync(
        CreateOrganizationRegistrationRequest request,
        CancellationToken cancellationToken = default);
}
