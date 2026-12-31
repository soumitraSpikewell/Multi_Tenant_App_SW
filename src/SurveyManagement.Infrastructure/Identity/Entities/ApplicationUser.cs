using Microsoft.AspNetCore.Identity;
using SurveyManagement.Infrastructure.Persistence.Auditing;

namespace SurveyManagement.Infrastructure.Identity.Entities;

public class ApplicationUser : IdentityUser<Guid>, IAuditableEntity
{
    // Null for System Administrators.
    // Organization-specific users belong to an organization.
    public Guid? OrganizationId { get; set; }

    // Forces temporary-credential users to change their password.
    public bool MustChangePassword { get; set; } = false;

    // Allows us to deactivate accounts without deleting their history.
    public bool IsActive { get; set; } = true;

    // Audit properties
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public Guid? CreatedByUserId { get; set; }

    public DateTime? ModifiedAtUtc { get; set; }

    public Guid? ModifiedByUserId { get; set; }
}