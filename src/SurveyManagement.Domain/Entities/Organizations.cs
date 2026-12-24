
using SurveyManagement.Domain.Enums;

namespace SurveyManagement.Domain.Entities;

public class Organization
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty; //Unique URL-friendly identifier

    public OrganizationStatus Status { get; set; }
        = OrganizationStatus.Pending;

    public DateTime CreatedAtUtc { get; set; }
        = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}
