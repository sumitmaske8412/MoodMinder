using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MoodMinder.Models;
using MoodMinder.Data;
using System.Threading.Tasks;

namespace MoodMinder.Pages.Prompts
{
    public class DeleteModel : PageModel
    {
        private readonly MoodMinderContext _context;
        public DeleteModel(MoodMinderContext context)
        {
            _context = context;
        }
        [BindProperty]
        public Prompt Prompt { get; set; }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Prompt = await _context.Prompts.FindAsync(id);
            if (Prompt == null)
            {
                return RedirectToPage("Index");
            }
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int id)
        {
            var prompt = await _context.Prompts.FindAsync(id);
            if (prompt != null)
            {
                _context.Prompts.Remove(prompt);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("Index");
        }
    }
}
