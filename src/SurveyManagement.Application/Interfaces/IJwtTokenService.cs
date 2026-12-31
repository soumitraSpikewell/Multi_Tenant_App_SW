
namespace SurveyManagement.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(
        Guid userId,
        string email,
        Guid? organizationId,
        IEnumerable<string> roles);
}
