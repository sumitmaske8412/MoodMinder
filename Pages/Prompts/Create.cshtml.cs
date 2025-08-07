using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MoodMinder.Models;
using MoodMinder.Data;
using System.Threading.Tasks;

namespace MoodMinder.Pages.Prompts
{
    public class CreateModel : PageModel
    {
        private readonly MoodMinderContext _context;
        public CreateModel(MoodMinderContext context)
        {
            _context = context;
        }
        [BindProperty]
        public Prompt Prompt { get; set; }
        public void OnGet()
        {
            Prompt = new Prompt();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            _context.Prompts.Add(Prompt);
            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
