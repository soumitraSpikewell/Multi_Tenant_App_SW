using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SurveyManagement.Infrastructure.Persistence.DatabaseModels.Entities;

namespace SurveyManagement.Infrastructure.Persistence.DatabaseModels.Context;

public partial class ScaffoldedDbContext : DbContext
{
    public ScaffoldedDbContext(DbContextOptions<ScaffoldedDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Organization> Organizations { get; set; }

    public virtual DbSet<OrganizationRegistrationRequest> OrganizationRegistrationRequests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Organization>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("organizations");

            entity.HasIndex(e => e.Slug, "IX_organizations_Slug").IsUnique();

            entity.Property(e => e.CreatedAtUtc).HasMaxLength(6);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Slug).HasMaxLength(150);
            entity.Property(e => e.Status).HasMaxLength(30);
            entity.Property(e => e.UpdatedAtUtc).HasMaxLength(6);
        });

        modelBuilder.Entity<OrganizationRegistrationRequest>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("organization_registration_requests");

            entity.HasIndex(e => e.Status, "IX_organization_registration_requests_Status");

            entity.HasIndex(e => e.SubmittedAtUtc, "IX_organization_registration_requests_SubmittedAtUtc");

            entity.Property(e => e.AdminEmail).HasMaxLength(254);
            entity.Property(e => e.AdminFullName).HasMaxLength(150);
            entity.Property(e => e.ContactPhone).HasMaxLength(20);
            entity.Property(e => e.OrganizationName).HasMaxLength(200);
            entity.Property(e => e.RequestedSlug).HasMaxLength(150);
            entity.Property(e => e.ReviewNotes).HasMaxLength(1000);
            entity.Property(e => e.ReviewedAtUtc).HasMaxLength(6);
            entity.Property(e => e.Status).HasMaxLength(30);
            entity.Property(e => e.SubmittedAtUtc).HasMaxLength(6);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
