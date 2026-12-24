using SurveyManagement.Domain.Entities;

namespace SurveyManagement.Application.Interfaces;

public interface IOrganizationRegistrationRepository
{
    Task<bool> OrganizationSlugExistsAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<bool> PendingRegistrationExistsAsync(
        string requestedSlug,
        string adminEmail,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        OrganizationRegistrationRequest request,
        CancellationToken cancellationToken = default);
}
