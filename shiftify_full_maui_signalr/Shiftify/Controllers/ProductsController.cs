using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shiftify.Data;
using Shiftify.Models;

namespace Shiftify.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProductsController(AppDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _db.Products.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Product p)
        {
            _db.Products.Add(p);
            await _db.SaveChangesAsync();
            return Ok(p);
        }
    }
}
