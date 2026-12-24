using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SurveyManagement.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOrganizationRegistrationRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "organization_registration_requests",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false),
                    OrganizationName = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    RequestedSlug = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    AdminFullName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    AdminEmail = table.Column<string>(type: "varchar(254)", maxLength: 254, nullable: false),
                    ContactPhone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    Status = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    SubmittedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ReviewedAtUtc = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ReviewNotes = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organization_registration_requests", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_organization_registration_requests_Status",
                table: "organization_registration_requests",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_organization_registration_requests_SubmittedAtUtc",
                table: "organization_registration_requests",
                column: "SubmittedAtUtc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "organization_registration_requests");
        }
    }
}
