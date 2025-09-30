using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shiftify.Data;
using Shiftify.Models;

namespace Shiftify.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SwapsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public SwapsController(AppDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _db.SwapRequests.Include(s => s.Shift).ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SwapRequest req)
        {
            req.CreatedAt = DateTime.UtcNow;
            _db.SwapRequests.Add(req);
            await _db.SaveChangesAsync();
            return Ok(req);
        }

        [HttpPost("{id}/accept")]
        public async Task<IActionResult> Accept(int id)
        {
            var req = await _db.SwapRequests.FindAsync(id);
            if (req == null) return NotFound();
            req.Status = "accepted";
            var shift = await _db.Shifts.FindAsync(req.ShiftId);
            if (shift != null && req.RequestedWithUserId.HasValue) shift.AssignedUserId = req.RequestedWithUserId;
            await _db.SaveChangesAsync();
            return Ok(req);
        }
    }
}
