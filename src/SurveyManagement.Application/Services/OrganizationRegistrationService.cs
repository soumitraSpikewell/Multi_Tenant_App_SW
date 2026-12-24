using System.Net.Mail;
using System.Text.RegularExpressions;
using SurveyManagement.Application.DTOs.OrganizationRegistration;
using SurveyManagement.Application.Interfaces;
using SurveyManagement.Domain.Entities;
using SurveyManagement.Domain.Enums;

namespace SurveyManagement.Application.Services;

public class OrganizationRegistrationService
    : IOrganizationRegistrationService
{
    private readonly IOrganizationRegistrationRepository _repository;

    public OrganizationRegistrationService(
        IOrganizationRegistrationRepository repository)
    {
        _repository = repository;
    }

    public async Task<OrganizationRegistrationResponse> RegisterAsync(
        CreateOrganizationRegistrationRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        // 1. Normalize input
        var organizationName = request.OrganizationName.Trim();
        var requestedSlug = request.RequestedSlug.Trim().ToLowerInvariant();
        var adminFullName = request.AdminFullName.Trim();
        var adminEmail = request.AdminEmail.Trim().ToLowerInvariant();
        var contactPhone = string.IsNullOrWhiteSpace(request.ContactPhone)
            ? null
            : request.ContactPhone.Trim();

        // 2. Validate required fields
        if (string.IsNullOrWhiteSpace(organizationName))
            throw new ArgumentException("Organization name is required.");

        if (organizationName.Length > 200)
            throw new ArgumentException("Organization name cannot exceed 200 characters.");

        if (string.IsNullOrWhiteSpace(adminFullName))
            throw new ArgumentException("Administrator name is required.");

        if (adminFullName.Length > 150)
            throw new ArgumentException("Administrator name cannot exceed 150 characters.");

        if (string.IsNullOrWhiteSpace(adminEmail) || adminEmail.Length > 254)
            throw new ArgumentException("A valid administrator email is required.");

        if (!MailAddress.TryCreate(adminEmail, out var parsedEmail) ||
            !string.Equals(parsedEmail.Address, adminEmail, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException("Administrator email format is invalid.");
        }

        if (string.IsNullOrWhiteSpace(requestedSlug))
            throw new ArgumentException("Organization URL slug is required.");

        if (requestedSlug.Length > 150 ||
            !Regex.IsMatch(requestedSlug, @"^[a-z0-9]+(?:-[a-z0-9]+)*$"))
        {
            throw new ArgumentException(
                "Slug must contain lowercase letters, numbers and single hyphens only.");
        }

        if (contactPhone is not null && contactPhone.Length > 20)
            throw new ArgumentException("Contact phone cannot exceed 20 characters.");

        // 3. Check whether organization already exists
        var organizationExists =
            await _repository.OrganizationSlugExistsAsync(
                requestedSlug, cancellationToken);

        if (organizationExists)
            throw new InvalidOperationException(
                "An organization with this URL slug already exists.");

        // 4. Check for duplicate pending registration
        var pendingRequestExists =
            await _repository.PendingRegistrationExistsAsync(
                requestedSlug,
                adminEmail,
                cancellationToken);

        if (pendingRequestExists)
            throw new InvalidOperationException(
                "A pending registration already exists for this slug or email.");

        // 5. Create registration entity
        var registration = new OrganizationRegistrationRequest
        {
            Id = Guid.NewGuid(),
            OrganizationName = organizationName,
            RequestedSlug = requestedSlug,
            AdminFullName = adminFullName,
            AdminEmail = adminEmail,
            ContactPhone = contactPhone,
            Status = RegistrationRequestStatus.Pending,
            SubmittedAtUtc = DateTime.UtcNow
        };

        // 6. Save registration
        await _repository.AddAsync(registration, cancellationToken);

        // 7. Return response DTO
        return new OrganizationRegistrationResponse
        {
            Id = registration.Id,
            OrganizationName = registration.OrganizationName,
            RequestedSlug = registration.RequestedSlug,
            AdminEmail = registration.AdminEmail,
            Status = registration.Status.ToString(),
            SubmittedAtUtc = registration.SubmittedAtUtc
        };
    }
}
