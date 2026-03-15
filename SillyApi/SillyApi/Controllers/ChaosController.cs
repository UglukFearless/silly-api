using Microsoft.AspNetCore.Mvc;
using SillyApi.Attributes;

namespace SillyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChaosController : ControllerBase
{
    [HttpFuck("life")]
    [ProducesResponseType(666)]
    public IActionResult Fuck()
    {
        return StatusCode(666, new
        {
            message = "Ritual completed!",
            timestamp = DateTime.UtcNow,
        });
    }

    [HttpPost("life")]
    [ProducesResponseType(200)]
    public IActionResult Post()
    {
        return Ok("Yes, I am still ok!");
    }
}
