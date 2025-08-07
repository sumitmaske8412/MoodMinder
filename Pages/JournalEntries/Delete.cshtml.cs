using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MoodMinder.Models;
using MoodMinder.Data;
using System.Threading.Tasks;

namespace MoodMinder.Pages.JournalEntries
{
    public class DeleteModel : PageModel
    {
        private readonly MoodMinderContext _context;
        public DeleteModel(MoodMinderContext context)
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
        public async Task<IActionResult> OnPostAsync(int id)
        {
            var entry = await _context.JournalEntries.FindAsync(id);
            if (entry != null)
            {
                _context.JournalEntries.Remove(entry);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("Index");
        }
    }
}
