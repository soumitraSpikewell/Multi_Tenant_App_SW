using SurveyManagement.Application.DTOs.Authentication;

namespace SurveyManagement.Application.Interfaces;

public interface IAuthenticationService
{
    Task<LoginResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);
}