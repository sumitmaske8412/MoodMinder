using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MoodMinder.Models;
using MoodMinder.Data;
using System.Threading.Tasks;

namespace MoodMinder.Pages.JournalEntries
{
    public class CreateModel : PageModel
    {
        private readonly MoodMinderContext _context;
        public CreateModel(MoodMinderContext context)
        {
            _context = context;
        }
        [BindProperty]
        public JournalEntry JournalEntry { get; set; }
        public void OnGet()
        {
            JournalEntry = new JournalEntry { Date = DateTime.Today };
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            _context.JournalEntries.Add(JournalEntry);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
