using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MoodMinder.Models;
using MoodMinder.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace MoodMinder.Pages.JournalEntries
{
    public class EditModel : PageModel
    {
        private readonly MoodMinderContext _context;
        public EditModel(MoodMinderContext context)
        {
            _context = context;
        }
        [BindProperty]
        public JournalEntry JournalEntry { get; set; }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            JournalEntry = await _context.JournalEntries.FindAsync(id);
            if (JournalEntry == null)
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
            _context.Attach(JournalEntry).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
