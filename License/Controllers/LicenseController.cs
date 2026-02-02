using License.Features.ActivateLicense;
using License.Features.AssignLicensesToOwner;
using License.Features.CheckLicenseExpiration;
using License.Features.DeactivateLicense;
using License.Features.GenerateKey;
using License.Features.GetAllLicenses;
using License.Features.GetAllLicensesForCurrentUser;
using License.Features.GetLicenseById;
using License.Features.NotifyCustomerAboutLicenseExpiration;
using License.Features.ObtainKey;
using License.Features.RequestLicenseRenewal;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace License.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class LicenseController : ControllerBase
{
    [HttpGet("GetAllLicenses")]
    [ProducesResponseType(typeof(GetAllLicensesResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> GetAllLicenses(IMediator mediator)
    {
        var query = new GetAllLicensesQuery();
        var licenses = await mediator.Send(query);
        return Ok(licenses);
    }

    [HttpGet("GetAllLicensesForCurrentUser")]
    [ProducesResponseType(typeof(GetAllLicensesForCurrentUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> GetAllLicensesForCurrentUser(IMediator mediator)
    {
        var query = new GetAllLicensesForCurrentUserQuery();
        var licenses = await mediator.Send(query);
        return Ok(licenses);
    }

    [HttpGet("GetLicenseById/{licenseId:guid}")]
    [ProducesResponseType(typeof(GetLicenseByIdResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> GetLicenseById(IMediator mediator, Guid licenseId)
    {
        var query = new GetLicenseByIdQuery(licenseId);
        var license = await mediator.Send(query);
        return Ok(license);
    }

    [HttpPost("AssignLicensesToOwner")]
    [ProducesResponseType(typeof(AssignLicensesToOwnerResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> AssignLicensesToOwner(
        IMediator mediator,
        [FromBody] AssignLicensesToOwnerCommand command
    )
    {
        var licenseIds = await mediator.Send(command);
        return Ok(licenseIds);
    }

    [HttpPost("GenerateKey")]
    [ProducesResponseType(typeof(GenerateKeyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> GenerateKey(
        IMediator mediator,
        [FromBody] GenerateKeyCommand command
    )
    {
        var response = await mediator.Send(command);
        return Ok(response);
    }

    [HttpPost("ObtainKey")]
    [ProducesResponseType(typeof(ObtainKeyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> ObtainKey(
        IMediator mediator,
        [FromBody] ObtainKeyCommand command
    )
    {
        var response = await mediator.Send(command);
        return Ok(response);
    }

    [HttpPost("ActivateLicense")]
    [ProducesResponseType(typeof(ActivateLicenseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> ActivateLicense(
        IMediator mediator,
        [FromBody] ActivateLicenseCommand command
    )
    {
        var response = await mediator.Send(command);
        return Ok(response);
    }

    [HttpGet("CheckLicenseExpiration/{licenseId:guid}")]
    [ProducesResponseType(typeof(CheckLicenseExpirationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> CheckLicenseExpiration(IMediator mediator, Guid licenseId)
    {
        var checkedLicenseId = await mediator.Send(
            new CheckLicenseExpirationCommand { LicenseId = licenseId }
        );
        return Ok(checkedLicenseId);
    }

    [HttpPost("DeactivateLicense")]
    [ProducesResponseType(typeof(DeactivateLicenseResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> DeactivateLicense(
        IMediator mediator,
        [FromBody] DeactivateLicenseCommand command
    )
    {
        var response = await mediator.Send(command);
        return Ok(response);
    }

    [HttpPost("NotifyCustomerAboutLicenseExpiration")]
    [ProducesResponseType(
        typeof(NotifyCustomerAboutLicenseExpirationResponse),
        StatusCodes.Status200OK
    )]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> NotifyCustomerAboutLicenseExpiration(
        IMediator mediator,
        [FromBody] NotifyCustomerAboutLicenseExpirationCommand command
    )
    {
        var response = await mediator.Send(command);
        return Ok(response);
    }

    [HttpPost("RequestLicenseRenewal")]
    [ProducesResponseType(typeof(RequestLicenseRenewalResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> RequestLicenseRenewal(
        IMediator mediator,
        [FromBody] RequestLicenseRenewalCommand command
    )
    {
        var response = await mediator.Send(command);
        return Ok(response);
    }
}
