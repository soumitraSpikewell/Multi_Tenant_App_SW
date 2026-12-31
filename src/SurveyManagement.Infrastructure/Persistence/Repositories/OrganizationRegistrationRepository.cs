
using Microsoft.EntityFrameworkCore;
using SurveyManagement.Application.Interfaces;
using SurveyManagement.Domain.Entities;
using SurveyManagement.Domain.Enums;
using SurveyManagement.Infrastructure.Persistence.DatabaseModels.Context;
using DatabaseOrganizationRegistrationRequest =
    SurveyManagement.Infrastructure.Persistence.DatabaseModels.Entities.OrganizationRegistrationRequest;

namespace SurveyManagement.Infrastructure.Persistence.Repositories;

public class OrganizationRegistrationRepository
    : IOrganizationRegistrationRepository
{
    private readonly ScaffoldedDbContext _context;

    public OrganizationRegistrationRepository(
        ScaffoldedDbContext context)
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
                    request.Status == RegistrationRequestStatus.Pending.ToString()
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
        var databaseRequest = new DatabaseOrganizationRegistrationRequest
        {
            Id = request.Id,
            OrganizationName = request.OrganizationName,
            RequestedSlug = request.RequestedSlug,
            AdminFullName = request.AdminFullName,
            AdminEmail = request.AdminEmail,
            ContactPhone = request.ContactPhone,
            Status = request.Status.ToString(),
            SubmittedAtUtc = request.SubmittedAtUtc,
            ReviewedAtUtc = request.ReviewedAtUtc,
            ReviewNotes = request.ReviewNotes
        };

        await _context.OrganizationRegistrationRequests
            .AddAsync(databaseRequest, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
