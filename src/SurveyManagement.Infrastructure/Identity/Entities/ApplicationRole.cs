using Microsoft.AspNetCore.Identity;
using SurveyManagement.Infrastructure.Persistence.Auditing;

namespace SurveyManagement.Infrastructure.Identity.Entities;

public class ApplicationRole : IdentityRole<Guid>, IAuditableEntity
{
    // Audit properties
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public Guid? CreatedByUserId { get; set; }

    public DateTime? ModifiedAtUtc { get; set; }

    public Guid? ModifiedByUserId { get; set; }
}