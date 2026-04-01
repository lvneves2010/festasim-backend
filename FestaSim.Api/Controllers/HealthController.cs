using Microsoft.AspNetCore.Mvc;

namespace FestaSim.Api.Controllers
{
    [ApiController]
    [Route("api/health")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                status = "ok",
                api = "FestaSim",
                timestamp = DateTime.Now
            });
        }
    }
}