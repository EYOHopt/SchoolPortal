using Microsoft.AspNetCore.Mvc;

namespace SchoolPortal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatusController : ControllerBase
{ 
    [HttpGet]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            Name = "Crestfield University Student Portal API",
            Version = "1.0.0",
            ServerTimeUtc = DateTime.UtcNow
        });
    }
}