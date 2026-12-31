
using Microsoft.AspNetCore.Mvc;
using SurveyManagement.Application.DTOs.OrganizationRegistration;
using SurveyManagement.Application.Interfaces;

namespace SurveyManagement.API.Controllers;

[ApiController]
[Route("api/organization-registration")]
public class OrganizationRegistrationController : ControllerBase
{
    private readonly IOrganizationRegistrationService _registrationService;

    public OrganizationRegistrationController(
        IOrganizationRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpPost]
    [ProducesResponseType(
        typeof(OrganizationRegistrationResponse),
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<OrganizationRegistrationResponse>> Register(
        [FromBody] CreateOrganizationRegistrationRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var response = await _registrationService.RegisterAsync(
                request,
                cancellationToken);

            return StatusCode(
                StatusCodes.Status201Created,
                response);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new
            {
                message = exception.Message
            });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new
            {
                message = exception.Message
            });
        }
    }
}
