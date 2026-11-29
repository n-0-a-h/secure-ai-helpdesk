using Microsoft.AspNetCore.Mvc;

namespace SecureAiHelpdesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            status = "Healthy",
            service = "Secure AI Helpdesk API",
            timestamp = DateTime.UtcNow
        });
    }
}