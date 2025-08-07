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
    public class UserPromptApiController : ControllerBase
    {
        private readonly MoodMinderContext _context;
        public UserPromptApiController(MoodMinderContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserPrompt>>> GetAll()
        {
            return await _context.UserPrompts.Include(up => up.Prompt).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UserPrompt>> Get(int id)
        {
            var userPrompt = await _context.UserPrompts.Include(up => up.Prompt).FirstOrDefaultAsync(up => up.Id == id);
            if (userPrompt == null) return NotFound();
            return userPrompt;
        }

        [HttpPost]
        public async Task<ActionResult<UserPrompt>> Create(UserPrompt userPrompt)
        {
            _context.UserPrompts.Add(userPrompt);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = userPrompt.Id }, userPrompt);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UserPrompt userPrompt)
        {
            if (id != userPrompt.Id) return BadRequest();
            _context.Entry(userPrompt).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userPrompt = await _context.UserPrompts.FindAsync(id);
            if (userPrompt == null) return NotFound();
            _context.UserPrompts.Remove(userPrompt);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
