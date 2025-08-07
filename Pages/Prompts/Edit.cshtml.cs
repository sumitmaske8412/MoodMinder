using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MoodMinder.Models;
using MoodMinder.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace MoodMinder.Pages.Prompts
{
    public class EditModel : PageModel
    {
        private readonly MoodMinderContext _context;
        public EditModel(MoodMinderContext context)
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
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            _context.Attach(Prompt).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
