using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MoodMinder.Models;
using MoodMinder.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace MoodMinder.Pages.MoodEntries
{
    public class EditModel : PageModel
    {
        private readonly MoodMinderContext _context;
        public EditModel(MoodMinderContext context)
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
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            _context.Attach(MoodEntry).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
