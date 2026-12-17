using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PatiCare.Controllers.Api;

[ApiController]
[Route("api/guvenlik")]
[Authorize]
public class GuvenlikApiController : ControllerBase
{
    [HttpGet("token")]
    [ResponseCache(NoStore = true,
        Location = ResponseCacheLocation.None)]
    public IActionResult Token(
        [FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(
            HttpContext);

        return Ok(new
        {
            token = tokens.RequestToken
        });
    }
}