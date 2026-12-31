using Microsoft.EntityFrameworkCore;
using MySql.EntityFrameworkCore.Extensions;
using SurveyManagement.Infrastructure.Persistence;

using SurveyManagement.Application.Interfaces;
using SurveyManagement.Application.Services;
using SurveyManagement.Infrastructure.Persistence.Repositories;

using Microsoft.AspNetCore.Identity;

using SurveyManagement.Infrastructure.Identity.Context;
using SurveyManagement.Infrastructure.Identity.Entities;

using SurveyManagement.Infrastructure.Persistence.DatabaseModels.Context;

using SurveyManagement.Infrastructure.Identity.Configuration;
using SurveyManagement.Infrastructure.Identity.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

using SurveyManagement.Infrastructure.Identity.Services;



var builder = WebApplication.CreateBuilder(args);

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySQL(connectionString));

builder.Services.AddDbContext<ScaffoldedDbContext>(options =>
    options.UseMySQL(connectionString));

builder.Services.AddDbContext<ApplicationIdentityDbContext>(options =>
    options.UseMySQL(connectionString));


builder.Services
    .AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(JwtOptions.SectionName))
    .Validate(options =>
        !string.IsNullOrWhiteSpace(options.Secret),
        "JWT Secret is missing.")
    .Validate(options =>
        options.Secret.Length >= 64,
        "JWT Secret must contain at least 64 characters.")
    .Validate(options =>
        !string.IsNullOrWhiteSpace(options.Issuer),
        "JWT Issuer is missing.")
    .Validate(options =>
        !string.IsNullOrWhiteSpace(options.Audience),
        "JWT Audience is missing.")
    .Validate(options =>
        options.AccessTokenExpirationMinutes > 0,
        "JWT expiration must be greater than zero.")
    .ValidateOnStart();


builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme =
            JwtBearerDefaults.AuthenticationScheme;

        options.DefaultChallengeScheme =
            JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        var jwtOptions = builder.Configuration
            .GetSection(JwtOptions.SectionName)
            .Get<JwtOptions>()
            ?? throw new InvalidOperationException(
                "JWT configuration is missing.");

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtOptions.Issuer,

                ValidateAudience = true,
                ValidAudience = jwtOptions.Audience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtOptions.Secret)),

                NameClaimType = ClaimTypes.NameIdentifier,
                RoleClaimType = ClaimTypes.Role,

                ClockSkew = TimeSpan.FromSeconds(30)
            };
    });


builder.Services
    .AddIdentity<ApplicationUser, ApplicationRole>(options =>
    {
        // Password policy
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;

        // User settings
        options.User.RequireUniqueEmail = true;

        // Lockout settings
        options.Lockout.AllowedForNewUsers = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(15);
    })
    .AddEntityFrameworkStores<ApplicationIdentityDbContext>()
    .AddDefaultTokenProviders();

// Application Layer
builder.Services.AddScoped<
    IOrganizationRegistrationService,
    OrganizationRegistrationService>();

// Infrastructure Layer
builder.Services.AddScoped<
    IOrganizationRegistrationRepository,
    OrganizationRegistrationRepository>();

builder.Services.AddScoped<
    IJwtTokenService,
    JwtTokenService>();

builder.Services.AddScoped<
    IAuthenticationService,
    AuthenticationService>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


//middleware
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();
