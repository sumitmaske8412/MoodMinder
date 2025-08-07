using Microsoft.AspNetCore.Mvc.RazorPages;
using MoodMinder.Models;
using MoodMinder.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace MoodMinder.Pages.Prompts
{
    public class IndexModel : PageModel
    {
        private readonly MoodMinderContext _context;
        public IndexModel(MoodMinderContext context)
        {
            _context = context;
        }
        public IList<Prompt> Prompts { get; set; }
        public async Task OnGetAsync()
        {
            Prompts = await _context.Prompts.ToListAsync();
        }
    }
}
