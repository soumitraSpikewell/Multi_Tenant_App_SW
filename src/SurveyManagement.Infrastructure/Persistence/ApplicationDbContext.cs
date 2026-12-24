
using Microsoft.EntityFrameworkCore;
using SurveyManagement.Domain.Entities;
using SurveyManagement.Domain.Enums;

namespace SurveyManagement.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Organization> Organizations =>
        Set<Organization>();

    public DbSet<OrganizationRegistrationRequest> OrganizationRegistrationRequests =>
        Set<OrganizationRegistrationRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Organization>(entity =>
        {
            entity.ToTable("organizations");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.Slug)
                .HasMaxLength(150)
                .IsRequired();

            entity.HasIndex(x => x.Slug)
                .IsUnique();

            entity.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.CreatedAtUtc)
                .IsRequired();
        });

        modelBuilder.Entity<OrganizationRegistrationRequest>(entity =>
        {
            entity.ToTable("organization_registration_requests");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.OrganizationName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.RequestedSlug)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.AdminFullName)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.AdminEmail)
                .HasMaxLength(254)
                .IsRequired();

            entity.Property(x => x.ContactPhone)
                .HasMaxLength(20);

            entity.Property(x => x.Status)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.SubmittedAtUtc)
                .IsRequired();

            entity.Property(x => x.ReviewNotes)
                .HasMaxLength(1000);

            entity.HasIndex(x => x.Status);

            entity.HasIndex(x => x.SubmittedAtUtc);
        });
    }
}
