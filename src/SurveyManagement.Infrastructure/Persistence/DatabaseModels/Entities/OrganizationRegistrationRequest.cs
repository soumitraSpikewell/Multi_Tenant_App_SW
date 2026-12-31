using System;
using System.Collections.Generic;

namespace SurveyManagement.Infrastructure.Persistence.DatabaseModels.Entities;

public partial class OrganizationRegistrationRequest
{
    public Guid Id { get; set; }

    public string OrganizationName { get; set; } = null!;

    public string RequestedSlug { get; set; } = null!;

    public string AdminFullName { get; set; } = null!;

    public string AdminEmail { get; set; } = null!;

    public string? ContactPhone { get; set; }

    public string Status { get; set; } = null!;

    public DateTime SubmittedAtUtc { get; set; }

    public DateTime? ReviewedAtUtc { get; set; }

    public string? ReviewNotes { get; set; }
}
