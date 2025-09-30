using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shiftify.Data;
using Shiftify.Models;

namespace Shiftify.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ShiftsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ShiftsController(AppDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _db.Shifts.Include(s => s.AssignedUser).ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Shift shift)
        {
            _db.Shifts.Add(shift);
            await _db.SaveChangesAsync();
            return Ok(shift);
        }

        [HttpPut("assign/{id}")]
        public async Task<IActionResult> Assign(int id, [FromBody] AssignDto dto)
        {
            var shift = await _db.Shifts.FindAsync(id);
            if (shift == null) return NotFound();
            shift.AssignedUserId = dto.UserId;
            shift.Status = "assigned";
            await _db.SaveChangesAsync();
            return Ok(shift);
        }
    }

    public class AssignDto { public int UserId { get; set; } }
}
