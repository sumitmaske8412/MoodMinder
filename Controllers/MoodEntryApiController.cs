using Microsoft.AspNetCore.Mvc;
using MoodMinder.Data;
using MoodMinder.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;

namespace MoodMinder.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Require authentication for all endpoints
    public class MoodEntryApiController : ControllerBase
    {
        private readonly MoodMinderContext _context;
        public MoodEntryApiController(MoodMinderContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MoodEntry>>> GetAll()
        {
            return await _context.MoodEntries.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MoodEntry>> Get(int id)
        {
            var entry = await _context.MoodEntries.FindAsync(id);
            if (entry == null) return NotFound();
            return entry;
        }

        [HttpPost]
        public async Task<ActionResult<MoodEntry>> Create(MoodEntry entry)
        {
            _context.MoodEntries.Add(entry);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = entry.Id }, entry);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, MoodEntry entry)
        {
            if (id != entry.Id) return BadRequest();
            _context.Entry(entry).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entry = await _context.MoodEntries.FindAsync(id);
            if (entry == null) return NotFound();
            _context.MoodEntries.Remove(entry);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
