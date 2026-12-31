
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SurveyManagement.Infrastructure.Identity.Entities;
using SurveyManagement.Infrastructure.Persistence.DatabaseModels.Entities;

namespace SurveyManagement.Infrastructure.Identity.Context;

public class ApplicationIdentityDbContext
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
    public ApplicationIdentityDbContext(
        DbContextOptions<ApplicationIdentityDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Users table
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("AspNetUsers");

            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(50);

            entity.Property(e => e.MustChangePassword)
                .HasDefaultValue(false);

            entity.Property(e => e.IsActive)
                .HasDefaultValue(true);

            entity.Property(e => e.CreatedAtUtc)
                .HasColumnType("datetime(6)");

            entity.Property(e => e.ModifiedAtUtc)
                .HasColumnType("datetime(6)");

            entity.HasOne<Organization>()
                .WithMany()
                .HasForeignKey(e => e.OrganizationId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Roles table
        builder.Entity<ApplicationRole>(entity =>
        {
            entity.ToTable("AspNetRoles");

            entity.Property(e => e.CreatedAtUtc)
                .HasColumnType("datetime(6)");

            entity.Property(e => e.ModifiedAtUtc)
                .HasColumnType("datetime(6)");
        });

        // Remaining ASP.NET Core Identity tables
        builder.Entity<IdentityUserClaim<Guid>>()
            .ToTable("AspNetUserClaims");

        builder.Entity<IdentityUserLogin<Guid>>()
            .ToTable("AspNetUserLogins");

        builder.Entity<IdentityUserToken<Guid>>()
            .ToTable("AspNetUserTokens");

        builder.Entity<IdentityRoleClaim<Guid>>()
            .ToTable("AspNetRoleClaims");

        builder.Entity<IdentityUserRole<Guid>>()
            .ToTable("AspNetUserRoles");
    }
}
