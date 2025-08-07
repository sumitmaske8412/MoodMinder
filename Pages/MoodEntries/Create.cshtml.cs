using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MoodMinder.Models;
using MoodMinder.Data;
using System.Threading.Tasks;

namespace MoodMinder.Pages.MoodEntries
{
    public class CreateModel : PageModel
    {
        private readonly MoodMinderContext _context;
        public CreateModel(MoodMinderContext context)
        {
            _context = context;
        }
        [BindProperty]
        public MoodEntry MoodEntry { get; set; }
        public void OnGet()
        {
            MoodEntry = new MoodEntry { Date = DateTime.Today };
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            _context.MoodEntries.Add(MoodEntry);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
