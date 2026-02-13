using Microsoft.AspNetCore.Mvc;

namespace xyz_dayz_manager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok("Welcome to XYZ DayZ Manager!");
        }
    }
}