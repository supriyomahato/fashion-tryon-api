using Microsoft.AspNetCore.Mvc;

namespace FashionTryOn.Api.Controllers;

[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "API is running",
            time = DateTime.UtcNow
        });
    }
}
