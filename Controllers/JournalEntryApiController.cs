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
    public class JournalEntryApiController : ControllerBase
    {
        private readonly MoodMinderContext _context;
        public JournalEntryApiController(MoodMinderContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<JournalEntry>>> GetAll()
        {
            return await _context.JournalEntries.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<JournalEntry>> Get(int id)
        {
            var entry = await _context.JournalEntries.FindAsync(id);
            if (entry == null) return NotFound();
            return entry;
        }

        [HttpPost]
        public async Task<ActionResult<JournalEntry>> Create(JournalEntry entry)
        {
            _context.JournalEntries.Add(entry);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = entry.Id }, entry);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, JournalEntry entry)
        {
            if (id != entry.Id) return BadRequest();
            _context.Entry(entry).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entry = await _context.JournalEntries.FindAsync(id);
            if (entry == null) return NotFound();
            _context.JournalEntries.Remove(entry);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
