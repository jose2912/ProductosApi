using Microsoft.AspNetCore.Mvc;

namespace ProductosApi.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Check()
        {
            return Ok(new { status = "API running", timestamp = DateTime.UtcNow });
        }
    }
}
