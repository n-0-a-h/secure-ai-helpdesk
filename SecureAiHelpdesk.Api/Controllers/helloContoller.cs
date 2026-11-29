using System.Runtime.Versioning;
using Microsoft.AspNetCore.Mvc;

namespace secureAiHelpdesk.api.controllers;

[ApiController]
[Route("api/[Controller]")]
public class helloController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new { message = "My custom code is running!" });
    }
}