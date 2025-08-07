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
    public class PromptApiController : ControllerBase
    {
        private readonly MoodMinderContext _context;
        public PromptApiController(MoodMinderContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Prompt>>> GetAll()
        {
            return await _context.Prompts.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Prompt>> Get(int id)
        {
            var prompt = await _context.Prompts.FindAsync(id);
            if (prompt == null) return NotFound();
            return prompt;
        }

        [HttpPost]
        public async Task<ActionResult<Prompt>> Create(Prompt prompt)
        {
            _context.Prompts.Add(prompt);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = prompt.Id }, prompt);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Prompt prompt)
        {
            if (id != prompt.Id) return BadRequest();
            _context.Entry(prompt).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var prompt = await _context.Prompts.FindAsync(id);
            if (prompt == null) return NotFound();
            _context.Prompts.Remove(prompt);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
