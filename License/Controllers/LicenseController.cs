using License.Features.AssignLicensesToCurrentUser;
using License.Features.GetAllLicenses;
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

    [HttpPost("AssignLicensesToOwner")]
    public async Task<ActionResult> AssignLicensesToOwner(IMediator mediator,
        [FromBody]
        AssignLicensesToOwnerCommand command)
    {
        var licenseIds = await mediator.Send(command);
        return Ok(licenseIds);
    }
}
