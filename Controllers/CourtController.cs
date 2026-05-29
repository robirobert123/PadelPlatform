using Microsoft.AspNetCore.Mvc;
using PadelPlatform.Data;
using Microsoft.EntityFrameworkCore;

namespace PadelPlatform.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourtController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CourtController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetCourts()
        {
            var courts = await _context.Courts
                .Where(c => c.IsAvailable)
                .ToListAsync();
            return Ok(courts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCourt(int id)
        {
            var court = await _context.Courts.FindAsync(id);
            if (court == null)
            {
                return NotFound( new {message = "Court not found"});
            }
            return Ok(court);
        }
    }
}
