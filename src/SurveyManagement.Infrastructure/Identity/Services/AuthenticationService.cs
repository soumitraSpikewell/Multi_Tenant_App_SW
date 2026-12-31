
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using SurveyManagement.Application.DTOs.Authentication;
using SurveyManagement.Application.Interfaces;
using SurveyManagement.Infrastructure.Identity.Configuration;
using SurveyManagement.Infrastructure.Identity.Entities;

namespace SurveyManagement.Infrastructure.Identity.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly JwtOptions _jwtOptions;

    public AuthenticationService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtTokenService jwtTokenService,
        IOptions<JwtOptions> jwtOptions)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenService = jwtTokenService;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<LoginResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Password))
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        var email = request.Email.Trim();

        var user = await _userManager.FindByEmailAsync(email);

        // Use a generic error to avoid revealing whether an account exists.
        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        var passwordResult =
            await _signInManager.CheckPasswordSignInAsync(
                user,
                request.Password,
                lockoutOnFailure: true);

        if (!passwordResult.Succeeded)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        var roles = await _userManager.GetRolesAsync(user);

        var accessToken = _jwtTokenService.GenerateAccessToken(
            user.Id,
            user.Email ?? email,
            user.OrganizationId,
            roles);

        return new LoginResponse
        {
            UserId = user.Id,
            Email = user.Email ?? email,
            OrganizationId = user.OrganizationId,
            AccessToken = accessToken,
            TokenType = "Bearer",
            ExpiresInSeconds =
                _jwtOptions.AccessTokenExpirationMinutes * 60,
            MustChangePassword = user.MustChangePassword,
            Roles = roles.ToList()
        };
    }
}
