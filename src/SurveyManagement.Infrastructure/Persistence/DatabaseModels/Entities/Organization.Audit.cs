using SurveyManagement.Infrastructure.Persistence.Auditing;

namespace SurveyManagement.Infrastructure.Persistence.DatabaseModels.Entities;

public partial class Organization : IAuditableEntity
{
	public Guid? CreatedByUserId { get; set; }
	public DateTime? ModifiedAtUtc { get; set; }
	public Guid? ModifiedByUserId { get; set; }
}