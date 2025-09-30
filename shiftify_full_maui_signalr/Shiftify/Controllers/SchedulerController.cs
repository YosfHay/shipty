using Microsoft.AspNetCore.Mvc;
using Shiftify.Services;

namespace Shiftify.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SchedulerController : ControllerBase
    {
        private readonly SchedulerService _scheduler;
        public SchedulerController(SchedulerService scheduler) { _scheduler = scheduler; }

        [HttpPost("run")]
        public async Task<IActionResult> Run()
        {
            var count = await _scheduler.RunSchedulerAsync();
            return Ok(new { assigned = count });
        }
    }
}
