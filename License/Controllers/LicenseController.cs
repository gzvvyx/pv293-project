using License.Features.ActivateLicense;
using License.Features.AssignLicensesToOwner;
using License.Features.CheckLicenseExpiration;
using License.Features.DeactivateLicense;
using License.Features.GenerateKey;
using License.Features.GetAllLicenses;
using License.Features.GetLicenseById;
using License.Features.NotifyCustomerAboutLicenseExpiration;
using License.Features.ObtainKey;
using License.Features.RenewLicense;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace License.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LicenseController : ControllerBase
{
    [HttpGet("GetAllLicenses")]
    public async Task<ActionResult> GetAllLicenses(IMediator mediator)
    {
        var query = new GetAllLicensesQuery();
        var licenses = await mediator.Send(query);
        return Ok(licenses);
    }

    [HttpGet("GetLicenseById/{licenseId:guid}")]
    public async Task<ActionResult> GetLicenseById(IMediator mediator, Guid licenseId)
    {
        var query = new GetLicenseByIdQuery(licenseId);
        var license = await mediator.Send(query);
        return Ok(license);
    }

    [HttpPost("AssignLicensesToOwner")]
    public async Task<ActionResult> AssignLicensesToOwner(IMediator mediator,
        [FromBody]
        AssignLicensesToOwnerCommand command)
    {
        var licenseIds = await mediator.Send(command);
        return Ok(licenseIds);
    }

    [HttpPost("GenerateKey")]
    public async Task<ActionResult> GenerateKey(IMediator mediator, [FromBody] GenerateKeyCommand command)
    {
        var response = await mediator.Send(command);
        return Ok(response);
    }

    [HttpPost("ObtainKey")]
    public async Task<ActionResult> ObtainKey(IMediator mediator, [FromBody] ObtainKeyCommand command)
    {
        var response = await mediator.Send(command);
        return Ok(response);
    }

    [HttpPost("ActivateLicense")]
    public async Task<ActionResult> ActivateLicense(IMediator mediator, [FromBody] ActivateLicenseCommand command)
    {
        var response = await mediator.Send(command);
        return Ok(response);
    }

    [HttpGet("CheckLicenseExpiration/{licenseId:guid}")]
    public async Task<ActionResult> CheckLicenseExpiration(IMediator mediator, Guid licenseId)
    {
        var checkedLicenseId = await mediator.Send(new CheckLicenseExpirationCommand
        {
            LicenseId = licenseId
        });
        return Ok(checkedLicenseId);
    }

    [HttpPost("DeactivateLicense")]
    public async Task<ActionResult> DeactivateLicense(IMediator mediator, [FromBody] DeactivateLicenseCommand command)
    {
        var response = await mediator.Send(command);
        return Ok(response);
    }

    [HttpPost("NotifyCustomerAboutLicenseExpiration")]
    public async Task<ActionResult> NotifyCustomerAboutLicenseExpiration(IMediator mediator,
        [FromBody] NotifyCustomerAboutLicenseExpirationCommand command)
    {
        var response = await mediator.Send(command);
        return Ok(response);
    }

    [HttpPost("RenewLicense")]
    public async Task<ActionResult> RenewLicense(IMediator mediator, [FromBody] RenewLicenseCommand command)
    {
        var response = await mediator.Send(command);
        return Ok(response);
    }
}
