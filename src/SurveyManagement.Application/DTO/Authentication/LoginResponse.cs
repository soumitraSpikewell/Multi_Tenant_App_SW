namespace SurveyManagement.Application.DTOs.Authentication;

public class LoginResponse
{
    public Guid UserId { get; set; }

    public string Email { get; set; } = string.Empty;

    public Guid? OrganizationId { get; set; }

    public string AccessToken { get; set; } = string.Empty;

    public string TokenType { get; set; } = "Bearer";

    public int ExpiresInSeconds { get; set; }

    public bool MustChangePassword { get; set; }

    public List<string> Roles { get; set; } = [];
}