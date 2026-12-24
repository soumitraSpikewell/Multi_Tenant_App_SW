using Microsoft.EntityFrameworkCore;
using SurveyManagement.Application.Interfaces;
using SurveyManagement.Domain.Entities;
using SurveyManagement.Domain.Enums;
using SurveyManagement.Infrastructure.Persistence;

namespace SurveyManagement.Infrastructure.Persistence.Repositories;

public class OrganizationRegistrationRepository
    : IOrganizationRegistrationRepository
{
    private readonly ApplicationDbContext _context;

    public OrganizationRegistrationRepository(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> OrganizationSlugExistsAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        return await _context.Organizations
            .AnyAsync(
                organization => organization.Slug == slug,
                cancellationToken);
    }

    public async Task<bool> PendingRegistrationExistsAsync(
        string requestedSlug,
        string adminEmail,
        CancellationToken cancellationToken = default)
    {
        return await _context.OrganizationRegistrationRequests
            .AnyAsync(
                request =>
                    request.Status == RegistrationRequestStatus.Pending
                    &&
                    (
                        request.RequestedSlug == requestedSlug
                        || request.AdminEmail == adminEmail
                    ),
                cancellationToken);
    }

    public async Task AddAsync(
        OrganizationRegistrationRequest request,
        CancellationToken cancellationToken = default)
    {
        await _context.OrganizationRegistrationRequests
            .AddAsync(request, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
