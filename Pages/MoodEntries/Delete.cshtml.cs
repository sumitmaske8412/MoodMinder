using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MoodMinder.Models;
using MoodMinder.Data;
using System.Threading.Tasks;

namespace MoodMinder.Pages.MoodEntries
{
    public class DeleteModel : PageModel
    {
        private readonly MoodMinderContext _context;
        public DeleteModel(MoodMinderContext context)
        {
            _context = context;
        }
        [BindProperty]
        public MoodEntry MoodEntry { get; set; }
        public async Task<IActionResult> OnGetAsync(int id)
        {
            MoodEntry = await _context.MoodEntries.FindAsync(id);
            if (MoodEntry == null)
            {
                return RedirectToPage("Index");
            }
            return Page();
        }
        public async Task<IActionResult> OnPostAsync(int id)
        {
            var entry = await _context.MoodEntries.FindAsync(id);
            if (entry != null)
            {
                _context.MoodEntries.Remove(entry);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage("Index");
        }
    }
}
