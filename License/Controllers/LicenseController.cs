using Microsoft.AspNetCore.Mvc;

namespace License.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LicenseController : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult> GetLicenses()
    {
        var licenses = Array.Empty<string>();
        return Ok(licenses);
    }
}
